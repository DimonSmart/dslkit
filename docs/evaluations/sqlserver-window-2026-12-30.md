# SQL Server 2022 window clauses

Baseline: master `80ba41c32b82261940c45416865dbdddb2b3fe40`.
The [WINDOW clause](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-window-transact-sql?view=sql-server-ver16)
allows multiple named specifications, forward/back references, partition,
order and frame clauses. [LAG](https://learn.microsoft.com/en-us/sql/t-sql/functions/lag-transact-sql?view=sql-server-ver16),
[LEAD](https://learn.microsoft.com/en-us/sql/t-sql/functions/lead-transact-sql?view=sql-server-ver16),
[FIRST_VALUE](https://learn.microsoft.com/en-us/sql/t-sql/functions/first-value-transact-sql?view=sql-server-ver16)
and [LAST_VALUE](https://learn.microsoft.com/en-us/sql/t-sql/functions/last-value-transact-sql?view=sql-server-ver16)
accept IGNORE/RESPECT NULLS in SQL Server 2022.

The SQL Server grammar adds these clauses using the existing expression and
window-frame rules. Named windows can be referenced by OVER or extended inside
its parentheses. The four value functions have their documented argument
shapes, and the NULLS modifier is not accepted on arbitrary functions.
WINDOW, the function names and the modifiers remain usable where ordinary
identifiers are valid. Snowflake productions are unchanged. Window reference
resolution, repeated window clauses and other database semantic constraints
are not checked by this syntactic parser.

## Paired audit

Same pinned public fixtures and ScriptDom TSql160Parser 170.191.0 as the
[previous grouping audit](sqlserver-grouping-sets-2026-12-30.md).

| Source | Paired valid statements | Before | After | Gains | Losses |
|---|---:|---:|---:|---:|---:|
| ScriptDom | 3713 | 1260 | 1283 | 23 | 0 |
| SQLFluff T-SQL | 1020 | 480 | 486 | 6 | 0 |
| **Total** | **4733** | **1740** | **1769** | **29** | **0** |

All 35 valid focused oracle cases parsed; 11 of 12 oracle-rejected cases
were rejected. The remaining discrepancy is a bracket-delimited name in
bare OVER; the reference parser rejects the example, whereas the grammar
uses its standard identifier rule. This is not presented as verified
SQL Server runtime behavior. The 35 new regression cases include
parse/format/reparse, significant-token preservation and malformed syntax.
Local SQL and Snowflake tests: 1,073 passed. Production build: zero warnings
or errors. Existing LALR conflicts increased from 383 to 390 (unresolved
382 to 389): four explicit value-function calls versus ordinary identifier
reductions, and three local WINDOW/contextual identifier or select-item
ambiguities. The paired corpus detected no accepted statement loss.
