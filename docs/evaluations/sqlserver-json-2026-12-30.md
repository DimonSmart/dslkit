# SQL Server 2022 JSON constructors

Baseline: master `a840dce2e0659781f97fe6dfd3f43e8333ba58f3`.
The [JSON_OBJECT](https://learn.microsoft.com/en-us/sql/t-sql/functions/json-object-transact-sql?view=sql-server-ver16)
and [JSON_ARRAY](https://learn.microsoft.com/en-us/sql/t-sql/functions/json-array-transact-sql?view=sql-server-ver16)
constructors support empty containers, nested expressions and explicit null handling.
This change adds the key/value colon syntax and NULL ON NULL / ABSENT ON NULL.
SQL Server 2025 RETURNING json is deliberately outside this SQL Server 2022 audit.

The existing contextual terminal distinguishes ABSENT ON NULL from the ordinary
identifier ABSENT. NULL is kept as an ordinary keyword: an earlier prototype
that recognized NULL ON NULL lexically also broke existing scalar functions
declared RETURNS NULL ON NULL INPUT. That regression has been tested and removed.
The additional focused cases exercise NEXT and LANGUAGE as identifiers before
the ABSENT modifier. Snowflake productions remain unchanged.

## Paired audit

Same fixtures and ScriptDom TSql160Parser 170.191.0 as the
[previous window audit](sqlserver-window-2026-12-30.md).

| Source | Paired valid statements | Before | After | Gains | Losses |
|---|---:|---:|---:|---:|---:|
| ScriptDom | 3713 | 1283 | 1301 | 18 | 0 |
| SQLFluff T-SQL | 1020 | 486 | 486 | 0 | 0 |
| **Total** | **4733** | **1769** | **1787** | **18** | **0** |

All 26 focused oracle-valid JSON cases passed; all 9 oracle-rejected cases
were rejected (including RETURNING json, accepted by the 170 parser).
37 additional regression cases include parse/format/reparse, significant-token
preservation, and the scalar-function regression. Local SQL/Snowflake tests:
1,110 passed. Production build: zero warnings or errors.
Two new local unresolved LR conflicts occur between explicit JSON constructor
calls and ordinary identifier reductions at opening parentheses. The paired
corpus detected no accepted statement loss or parser exception.
