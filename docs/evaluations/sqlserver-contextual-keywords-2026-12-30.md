# SQL Server contextual keywords

The earlier corpus audit showed that duplicating identifier productions for
hundreds of contextual words created excessive LALR conflicts. This change
adds a grammar opt-in instead, inspired by [SQLite Lemon's fallback mechanism](https://sqlite.org/lemon.html).

- The actual keyword action takes priority. Only a missing action allows a
  configured keyword to act as the identifier terminal. Reductions do not
  consume the token, so the original keyword is considered again after a
  reduction. A fallback shift preserves the lexeme, position and trivia.
- `GrammarBuilder.WithContextualKeywords` attaches a read-only map to the
  built grammar; ordinary parsers and existing grammar providers continue to
  work without configuration. The SQL Server catalog is an explicit 406-word
  list verified by ScriptDom 170.191.0's TSql160Parser.ValidateIdentifier.
  Reserved words are not in the map. Snowflake is not opted in.
- DML triggers now explicitly accept INSERT, UPDATE and DELETE, while the
  existing DDL/logon syntax uses a separate event list. This prevents a
  contextual word like PATH from silently becoming a DML trigger event.
  See [Microsoft CREATE TRIGGER documentation](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-trigger-transact-sql?view=sql-server-ver16).

## Paired results

Same frozen sources and same pairing rules as the original audit, starting
from master `fc1f67c2e6a540bb0ff34333a7845b2bc3d95997`.

| Source | Paired statements | Before | After | Gained | Rejected after |
|---|---:|---:|---:|---:|---:|
| ScriptDom | 3713 | 1209 | 1248 | 41 | 2 |
| SQLFluff T-SQL | 1020 | 457 | 478 | 21 | 0 |
| WideWorldImporters structural | 803 | 721 | 745 | 24 | 0 |
| Extra Microsoft samples | 4299 | 3890 | 4061 | 171 | 0 |
| Generated matrix | 1404 | 770 | 1204 | 434 | 0 |
| Extracted test literals | 561 | 514 | 534 | 20 | 0 |
| **Total** | **11800** | **7561** | **8270** | **711** | **2** |

The two removed occurrences are ScriptDom-accepted syntactic fixtures
`CREATE TRIGGER ... ON DATABASE FOR INSERT ...` and
`CREATE TRIGGER ... ON ALL SERVER FOR INSERT ...` from MiscTests90.sql.
Microsoft documents INSERT as a table/view DML event, not a database/server
DDL event. They are intentionally rejected, with regression tests.
No other accepted statement was lost. Full valid files: 1646/3014 to
2167/3014. No new oracle-rejected files accepted in the existing curated
negative sets. Conflict count is unchanged at 382 (381 unresolved).

The qualification `CREATE TABLE dbo.WAITFOR (Id int)` was found to be accepted
both before and after the change (ScriptDom rejects it); this existing
grammar permissiveness is separate from keyword fallback. Older qualified
DROP INDEX / DROP STATISTICS shorthand forms remain unsupported; they are
valid SQL and no longer treated as negative keyword tests.

All 36 bare-word DML matrix examples (NAME/SOURCE/TARGET/POLICY in nine
contexts) and the GRAPH label were independently accepted by ScriptDom
and by the revised grammar. The old tests had characterized the previous
parser's restrictions, rather than actual SQL syntax. Corrected expectations
keep reserved-word negatives. Formatting tests check case and comment
preservation. 1,025 focused local tests passed; the complete solution
(including WASM visualizer) is verified by hosted CI.

The reusable optional [corpus audit tool](../../tools/SqlCorpusAudit/README.md)
allows repeating comparisons on the same inputs without shipping external
test corpora. It is not a production dependency.
