# SQL Server 2022 corpus audit

Baseline: DslKit `b1f1e4dbd8c6c3f2800b3a160dc981e21cbd9277`. Oracle: Microsoft.SqlServer.TransactSql.ScriptDom 170.191.0, using TSql160Parser (SQL Server 2022); quoted identifiers enabled, with a second pass disabled if necessary. TSql170 was used only to label newer syntax among excluded files. This is a syntactic differential audit, not a database execution test or a claim of full dialect coverage. A file rejected by the oracle was not counted as a valid file. Each top-level statement from a valid script was also parsed independently by the oracle before testing DSLKit. Repeated statements are included in counts; hashes make deduplication possible.

## Baseline

| Source | Files examined | Oracle-valid files | DSLKit files accepted | Valid statements | DSLKit statements accepted |
|---|---:|---:|---:|---:|---:|
| [Microsoft ScriptDOM fixtures](https://github.com/microsoft/SqlScriptDOM/tree/7ab66e52a8da66436d2bc884993a4fd6508211e3/Test/SqlDom/TestScripts) | 496 | 431 | 63 | 3713 | 1166 |
| [SQLFluff T-SQL fixtures](https://github.com/sqlfluff/sqlfluff/tree/faec7ee8feaca87d74caeb578b5313840cfee94b/test/fixtures/dialects/tsql) | 224 | 168 | 61 | 1020 | 436 |
| [WideWorldImporters SSDT](https://github.com/microsoft/sql-server-samples/tree/7f0630c531f83af7b78e371e55401c71b2c0de9c/samples/databases/wide-world-importers/wwi-ssdt) | 336 | 335 | 201 | 3777 | 3626 |
| Microsoft SQL Server samples (features, demos, AdventureWorks, same revision) | 628 | 262 | 107 | 4299 | 3814 |
| Generated expression, predicate, identifier and paging matrix | 1695 | 1404 | 620 | 1404 | 620 |
| SQL-looking literals extracted from repository MS SQL tests (including inferred contexts) | 1067 | 464 | 414 | 561 | 513 |

Total: **14,774 oracle-valid statement occurrences; 12,584 distinct exact trimmed texts; 4,599 rejected occurrences.** This includes intentional unsupported features, Azure/Synapse features, and a high volume of repeated bulk INSERT values; it must not be interpreted as a random production-SQL success probability. There were no exceptions in the baseline runs.

## Candidate regression comparison

The final candidate reran all ScriptDOM, SQLFluff, extra Microsoft samples, generated matrix and extracted-test statements, plus the 285 WideWorldImporters structural files (excluding post-deployment data population). Identical file/source offset and statement type were paired.

| Source | Paired valid statements | Before | After | Newly accepted | Previously accepted now rejected |
|---|---:|---:|---:|---:|---:|
| ScriptDOM | 3713 | 1166 | 1209 | 43 | 0 |
| SQLFluff | 1020 | 436 | 457 | 21 | 0 |
| WideWorldImporters structure | 803 | 673 | 721 | 48 | 0 |
| Extra Microsoft samples | 4299 | 3814 | 3890 | 76 | 0 |
| Matrix | 1404 | 620 | 770 | 150 | 0 |
| Extracted test literals | 561 | 513 | 514 | 1 | 0 |
| **Total** | **11800** | **7222** | **7561** | **339** | **0** |

The 2,974 post-deployment statements were measured on baseline but not repeated on the candidate. A local isolated test project ran the existing SQL Server and Snowflake tests, excluding visualizer dependencies: 1,019 passed. The full solution requires hosted CI for the WebAssembly build; the local sandbox could not create the MSBuild task-host named pipe. Actual grammar conflicts decreased from 384 (383 unresolved) to 382 (381 unresolved). The remaining new ambiguity concerns `FETCH` after singular `ROW`; the differential and cursor/paging tests must continue to guard it. Earlier prototype versions adding large contextual identifier sets sharply increased conflicts (up to 823); those changes were deliberately discarded.

## Corrected existing test assumptions

- `PERIOD FOR SYSTEM_TIME` is part of the CREATE TABLE element list. The old positive case had the period after the closing parenthesis. The negative reserved-column case now uses the correct syntactic location, and the misplaced period is rejected.
- Parenthesized stored-procedure parameter lists are accepted by the SQL Server reference parser and occur in Microsoft's real WideWorldImporters procedures. An old negative test prohibited this valid form; the replacement tests an unbalanced parameter list instead.
- `GRANT` recipients and grantor are single principal names, not schema-qualified object names. A dotted principal name must be delimited (e.g. `[dbo.role]`). Existing AST and formatter tests now preserve that valid form.
- `OPENQUERY` expects the linked server identifier, not a string literal, and a query string. The DELETE-target grammar and regression fixture were corrected.
- `PARTITION = ALL` is a valid ALTER INDEX selector; `ON PARTITIONS (ALL)` is not a partition number list. Tests now distinguish the two and retain ownership/formatting checks.
- `UPDATE STATISTICS` FULLSCAN and SAMPLE are mutually exclusive. The previous positive fixture combined them; corrected to two statements. General cross-option semantic validation is deliberately not added to the CFG.

## Changes retained

The first set of proven changes covers quantified comparisons, IS DISTINCT FROM, AT TIME ZONE (existing contextual multi-keyword mechanism), paging spelling variants, HAVING without GROUP BY, GROUP BY ALL, SELECT assignment aliases, a few legal built-in function names, INSERT DEFAULT VALUES, UPDATE OUTPUT, procedure parameters, correct PERIOD placement and the principal/partition/OPENQUERY fixes. The UPDATE formatter used an assumed child offset for WHERE; it now visits the actual remaining parse-tree children, so OUTPUT/FROM are not lost. Regression tests also assert normalized significant-token conservation after formatting.

## Further work, by usefulness

1. **Contextual identifiers (not keyword soup).** The generated matrix shows valid non-reserved names such as TYPE, FORMAT, SIZE, PATH, GRAPH and RESULT being rejected in identifier contexts. Several existing negative tests intentionally constrain PATH/GRAPH. Do not blanket-enable every keyword or simply change these assertions without fixing contextual token selection. A better architecture needs a specification and comparison against reserved-word and contextual-word cases.
2. **Temporal options.** SYSTEM_VERSIONING and its HISTORY_TABLE/DATA_CONSISTENCY_CHECK options constitute the next real WWI table failures. A trial accepted them but reserved words globally and increased LALR conflicts. A clean solution should preserve identifiers and address contextual recognition first.
3. **Common query syntax.** ROLLUP/CUBE/GROUPING SETS mixtures, named windows and IGNORE/RESPECT NULLS, TABLESAMPLE, JSON_OBJECT with colon, full-text predicates, typed CAST/CONVERT syntax and method calls need specific productions and valid/invalid tests. Prioritize reporting queries over administrative SQL.
4. **DDL and security.** CREATE/ALTER/DROP SEQUENCE, index and partition syntax, and GRANT/DENY/REVOKE permissions. Sequence creation is important in the real sample schema. Large admin subsystems and Synapse-specific constructs can be deferred.
5. **Validate own tests carefully.** Oracle-rejected positive literals are candidates, not automatically broken tests: SQLCMD substitution, batch boundaries, unsupported reference-parser constructs, and documented DBCC options are legitimate exceptions. Also, the oracle accepts some structurally legal SQL that a real database will reject on semantic grounds (e.g. invalid collation names, some DBCC arguments). Keep syntax and semantic checks separate. Do not make a blanket “all ScriptDOM disagreements are bugs” rule.

References: [CREATE TABLE](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql?view=sql-server-ver16), [GRANT object permissions](https://learn.microsoft.com/en-us/sql/t-sql/statements/grant-object-permissions-transact-sql?view=sql-server-ver16), [OPENQUERY](https://learn.microsoft.com/en-us/sql/t-sql/functions/openquery-transact-sql?view=sql-server-ver16), [UPDATE STATISTICS](https://learn.microsoft.com/en-us/sql/t-sql/statements/update-statistics-transact-sql), [IS DISTINCT FROM](https://learn.microsoft.com/en-us/sql/t-sql/queries/is-distinct-from-transact-sql?view=sql-server-ver16).
