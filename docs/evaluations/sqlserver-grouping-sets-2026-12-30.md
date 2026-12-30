# SQL Server grouping expressions

Starting point: master `cb778e17fdfd665ae5af5001e79758626e4da619`.
The [Microsoft GROUP BY syntax](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-group-by-transact-sql?view=sql-server-ver16)
distinguishes scalar grouping expressions, grouping sets, grand totals,
ROLLUP/CUBE with composite groups, and the legacy WITH modifiers.

The SQL Server grammar now accepts mixed lists of grouping expressions and
GROUPING SETS/ROLLUP/CUBE, including empty grand-total groups. Composite
groups are supported within grouping sets and ROLLUP/CUBE, not as arbitrary
top-level tuples. The legacy WITH modifiers remain separate from modern
grouping constructs. The existing Snowflake grammar is unchanged.
ROLLUP/CUBE remain legal identifiers when used without the grouping-call
syntax; two local shift/reduce conflicts on '(' intentionally select the
grouping-call production. A previous singleton ExpressionList conflict is
gone: total conflicts 382 to 383 (381 to 382 unresolved).

## Differential audit

Same frozen source revisions and SQL Server 2022 ScriptDom oracle as the
[original audit](sqlserver-2022-corpus-audit-2026-12-30.md). Re-ran the two
public query-heavy fixture corpora, not the entire earlier six-source
corpus. The oracle is a syntax reference rather than a database engine.

| Source | Paired valid statements | Before | After | Gains | Losses |
|---|---:|---:|---:|---:|---:|
| ScriptDom | 3713 | 1248 | 1260 | 12 | 0 |
| SQLFluff T-SQL | 1020 | 478 | 480 | 2 | 0 |
| **Total** | **4733** | **1726** | **1740** | **14** | **0** |

No exceptions. The new targeted oracle matrix accepted 16/16 valid cases
(previously 9/16) and rejected 7/7 malformed cases (previously 5/7).
15 regression fixtures include positive parse/format/reparse and
significant-token preservation plus negatives. The isolated local SQL and
Snowflake suite passed 1,038 tests. Full solution verification is delegated
to the existing CI workflow. Named windows and SQL Server JSON constructors
are separate follow-up improvements.
