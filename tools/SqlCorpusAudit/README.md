# SQL corpus audit

Optional research utility, not included in the production solution. It compares
the SQL Server dialect against Microsoft ScriptDom TSql160Parser (SQL Server 2022).

```sh
dotnet run -c Release --project tools/SqlCorpusAudit -- /path/to/sql/corpus label results.jsonl
```

Add `--check-negative` for curated syntax-negative fixtures. Input directories
are scanned recursively; each oracle-valid file and independently valid top-level
statement is tested. JSON lines contain the input path, statement offset, SQL
type, oracle result, acceptance, and diagnostics. Match records by file, kind
and offset to compare identical corpora across revisions. Identical statements
are marked by hash. Keep source versions fixed, and keep confidential SQL out
of published reports. ScriptDom is an independent syntax oracle, not a database
semantic validator. See the [original corpus audit](../../docs/evaluations/sqlserver-2022-corpus-audit-2026-12-30.md).
