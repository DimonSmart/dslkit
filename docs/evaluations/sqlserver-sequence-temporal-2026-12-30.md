# SQL Server sequences and temporal table DDL

Starting point: master `971d3b94c4bd4c4368f774016b42b91af22643a1`.
The [CREATE SEQUENCE](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-sequence-transact-sql?view=sql-server-ver16),
[ALTER SEQUENCE](https://learn.microsoft.com/en-us/sql/t-sql/statements/alter-sequence-transact-sql?view=sql-server-ver16),
[CREATE TABLE](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql?view=sql-server-ver16)
and [ALTER TABLE](https://learn.microsoft.com/en-us/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)
syntax references define the applicable SQL Server clauses.

The SQL Server module now registers CREATE/ALTER/DROP SEQUENCE. Creation
and alteration share the cache, range, increment and cycle options; the
CREATE-only AS/START WITH and ALTER-only RESTART forms are separate.
NEXT VALUE FOR uses the actual VALUE keyword instead of accepting any
identifier in that position. Existing contextual identifier fallback preserves
the 21 newly introduced keywords as ordinary identifiers where appropriate.
CREATE TABLE and ALTER TABLE SET share one SYSTEM_VERSIONING option,
including history table, consistency check and retention period. ALTER TABLE
ADD can combine period and column definitions in a single existing list.
The Snowflake branch retains its previous productions.

## Differential audit

Same frozen source revisions and SQL Server 2022 ScriptDom oracle as the
[original audit](sqlserver-2022-corpus-audit-2026-12-30.md).
WideWorldImporters includes the 285 structural SQL files, excluding the
large post-deployment data population scripts. Pairing uses file, statement
offset, type and exact SQL hash.

| Source | Paired valid statements | Before | After | Gains | Losses |
|---|---:|---:|---:|---:|---:|
| ScriptDom | 3713 | 1301 | 1334 | 33 | 0 |
| SQLFluff T-SQL | 1020 | 486 | 505 | 19 | 0 |
| WideWorldImporters structure | 803 | 745 | 790 | 45 | 0 |
| **Total** | **5536** | **2532** | **2629** | **97** | **0** |

No exceptions. The new targeted oracle matrix accepted 47/47 valid cases
(including the individually tested ordinary identifiers) and rejected 12/12
malformed cases. The previous grammar wrongly accepted NEXT bogus FOR.
40 new local regression fixtures verify parsing, significant-token-preserving
formatting and reparsing, or syntax rejection; 1,150 focused SQL and
Snowflake tests passed. LALR conflicts fell from 392 (391 unresolved) to
367 (366 unresolved). This is a syntactic grammar, not a database semantic
validator: duplicate sequence options, compatible data types, valid bounds
and table definitions still require semantic/database validation.

The real WideWorldImporters structural corpus is now 790/803 (98.38%).
The remaining failures are outside the narrowly supported sequence/temporal
DDL scope; do not broaden them by accepting arbitrary keyword sequences.
In particular, old ScriptDom fixtures using generated SUSER_SID/SUSER_SNAME
are not added merely because the oracle accepts them.
