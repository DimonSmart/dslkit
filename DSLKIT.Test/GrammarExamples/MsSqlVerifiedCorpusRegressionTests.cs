using System;
using System.Collections.Generic;
using System.Linq;
using DSLKIT.Parser;
using DSLKIT.GrammarExamples.MsSql;
using FluentAssertions;
using Xunit;

namespace DSLKIT.Test.GrammarExamples
{
    public sealed class MsSqlVerifiedCorpusRegressionTests
    {
        [Theory]
        [InlineData("SELECT * FROM t WHERE a IS DISTINCT FROM b;")]
        [InlineData("SELECT * FROM t WHERE a IS NOT DISTINCT FROM b;")]
        [InlineData("SELECT * FROM t WHERE a = ANY (SELECT b FROM u);")]
        [InlineData("SELECT * FROM t WHERE a > ALL (SELECT b FROM u);")]
        [InlineData("SELECT * FROM t WHERE a <= SOME (SELECT b FROM u);")]
        [InlineData("SELECT a FROM t ORDER BY a OFFSET 1 ROW FETCH FIRST 2 ROWS ONLY;")]
        [InlineData("SELECT a FROM t ORDER BY a OFFSET 1 ROWS FETCH NEXT 1 ROW ONLY;")]
        [InlineData("SELECT COUNT(*) FROM t HAVING COUNT(*) > 1;")]
        [InlineData("SELECT COUNT(*) FROM t WHERE a=1 HAVING COUNT(*) > 1;")]
        [InlineData("INSERT INTO t DEFAULT VALUES;")]
        [InlineData("INSERT INTO t OUTPUT inserted.id DEFAULT VALUES;")]
        [InlineData("UPDATE dbo.t SET a=1 OUTPUT inserted.a WHERE id=2;")]
        [InlineData("UPDATE t SET a=u.b OUTPUT inserted.a FROM dbo.t AS t JOIN dbo.u AS u ON t.id=u.id WHERE t.id=2;")]
        [InlineData("SELECT Result = a + 1 FROM t;")]
        [InlineData("SELECT TRIM(' test ') AS Result;")]
        [InlineData("SELECT a FROM t GROUP BY ALL a;")]
        [InlineData("CREATE PROCEDURE dbo.p (@a int) AS SELECT @a;")]
        [InlineData("SELECT d AT TIME ZONE 'UTC' AT TIME ZONE 'Central European Standard Time' FROM t;")]
        [InlineData("SELECT d AT /* timezone */ TIME ZONE 'UTC' FROM t;")]
        [InlineData("SELECT CONCAT(a,b), CHECKSUM(a), SCHEMA_NAME() FROM dbo.t;")]
        [InlineData("CREATE TABLE dbo.t (id int PRIMARY KEY, ValidFrom datetime2 GENERATED ALWAYS AS ROW START NOT NULL, ValidTo datetime2 GENERATED ALWAYS AS ROW END NOT NULL, PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo));")]
        [InlineData("GRANT SELECT ON dbo.t TO [dbo.role];")]
        [InlineData("DELETE FROM OPENQUERY([RemoteServer], 'SELECT id FROM t') WHERE id = 1;")]
        [InlineData("SELECT a,b,SUM(v) FROM t GROUP BY a, GROUPING SETS ((b), ());")]
        [InlineData("SELECT a,b,SUM(v) FROM t GROUP BY GROUPING SETS (a,b,());")]
        [InlineData("SELECT a,b,c,SUM(v) FROM t GROUP BY ROLLUP(a,(b,c));")]
        [InlineData("SELECT a,b,c,SUM(v) FROM t GROUP BY CUBE((a,b),c);")]
        [InlineData("SELECT a,b,c,SUM(v) FROM t GROUP BY GROUPING SETS (ROLLUP(a,b), CUBE(a,c), ());")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY ();")]
        [InlineData("SELECT a FROM t GROUP BY GROUPING SETS(a), ROLLUP(a);")]
        [InlineData("SELECT rollup, cube, grouping, sets FROM t GROUP BY rollup,cube,grouping,sets;")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (PARTITION BY b);")]
        [InlineData("SELECT SUM(a) OVER (w ORDER BY a) FROM t WINDOW w AS (PARTITION BY b);")]
        [InlineData("SELECT SUM(a) OVER (w ROWS BETWEEN CURRENT ROW AND 1 FOLLOWING) FROM t WINDOW w AS (ORDER BY a);")]
        [InlineData("SELECT SUM(a) OVER (w PARTITION BY b ROWS UNBOUNDED PRECEDING) FROM t WINDOW w AS (ORDER BY a);")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (w2), w2 AS (PARTITION BY b);")]
        [InlineData("SELECT SUM(a) OVER w FROM t GROUP BY a,b HAVING SUM(a)>1 WINDOW w AS (PARTITION BY b) ORDER BY a;")]
        [InlineData("SELECT ROW_NUMBER() OVER w FROM t WHERE a > 0 WINDOW w AS (ORDER BY a);")]
        [InlineData("SELECT FIRST_VALUE(a) IGNORE NULLS OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT LAST_VALUE(a) RESPECT NULLS OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT LAG(a,1,0) IGNORE NULLS OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT LEAD(a) RESPECT NULLS OVER w FROM t WINDOW w AS (ORDER BY b);")]
        [InlineData("SELECT FIRST_VALUE(a) OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT window FROM t;")]
        [InlineData("SELECT ignore,respect,nulls FROM t;")]
        [InlineData("SELECT LAG AS x, LEAD AS y, FIRST_VALUE, LAST_VALUE FROM t;")]
        [InlineData("SELECT LAG(a) OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS ();")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (w2 ROWS UNBOUNDED PRECEDING), w2 AS (ORDER BY a);")]
        [InlineData("SELECT * FROM window;")]
        [InlineData("SELECT window = 1;")]
        [InlineData("SELECT 1 window FROM t;")]
        [InlineData("SELECT 1 AS window FROM t;")]
        [InlineData("SELECT a FROM t AS window;")]
        [InlineData("SELECT dbo.FIRST_VALUE(a,b) FROM t;")]
        [InlineData("SELECT 1 ignore, 2 respect, 3 nulls FROM t;")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (ORDER BY a) UNION ALL SELECT SUM(a) OVER w FROM t WINDOW w AS (ORDER BY a);")]
        [InlineData("SELECT SUM(a) OVER (w) FROM t WINDOW w AS (ORDER BY a);")]
        [InlineData("SELECT JSON_OBJECT();")]
        [InlineData("SELECT JSON_OBJECT('name':'value');")]
        [InlineData("SELECT JSON_OBJECT('name':'value', 'type':1 NULL ON NULL);")]
        [InlineData("SELECT JSON_OBJECT(NULL ON NULL);")]
        [InlineData("SELECT JSON_OBJECT(ABSENT ON NULL);")]
        [InlineData("SELECT JSON_OBJECT('name':'value', 'type':NULL ABSENT ON NULL);")]
        [InlineData("SELECT JSON_OBJECT('name':'value', 'type':JSON_OBJECT('type_id':1, 'name':'a'));")]
        [InlineData("SELECT JSON_OBJECT('user_name':USER_NAME(), @id_key:@id_value, 'sid':(SELECT @@SPID));")]
        [InlineData("SELECT JSON_OBJECT('name':'value', 'type':JSON_ARRAY(1, 2));")]
        [InlineData("SELECT JSON_ARRAY();")]
        [InlineData("SELECT JSON_ARRAY(NULL);")]
        [InlineData("SELECT JSON_ARRAY(NULL ON NULL);")]
        [InlineData("SELECT JSON_ARRAY(ABSENT ON NULL);")]
        [InlineData("SELECT JSON_ARRAY('a', 1, NULL, 2 NULL ON NULL);")]
        [InlineData("SELECT JSON_ARRAY('a', 1, NULL, 2 ABSENT ON NULL);")]
        [InlineData("SELECT JSON_ARRAY('a', JSON_OBJECT('name':'value', 'type':1 NULL ON NULL) NULL ON NULL);")]
        [InlineData("SELECT JSON_ARRAY(NULL NULL ON NULL);")]
        [InlineData("SELECT JSON_ARRAY(absent ABSENT /*test*/ ON NULL) FROM t;")]
        [InlineData("SELECT JSON_OBJECT('x':NULL NULL /*test*/ ON NULL);")]
        [InlineData("SELECT JSON_OBJECT, JSON_ARRAY, ABSENT FROM t;")]
        [InlineData("SELECT 1 AS JSON_OBJECT, 2 AS JSON_ARRAY;")]
        [InlineData("SELECT dbo.JSON_OBJECT(1,2), dbo.JSON_ARRAY(1,2);")]
        [InlineData("CREATE OR ALTER FUNCTION sales.ComputeDiscount(@amount FLOAT, @discount FLOAT) RETURNS FLOAT WITH RETURNS NULL ON NULL INPUT AS BEGIN RETURN @amount - (@amount * @discount / 100); END;")]
        [InlineData("SELECT ABSENT, JSON_ARRAY(ABSENT), JSON_OBJECT(ABSENT:1) FROM t;")]
        [InlineData("SELECT JSON_ARRAY([next] ABSENT ON NULL) FROM t;")]
        [InlineData("SELECT JSON_ARRAY(NEXT ABSENT ON NULL) FROM t;")]
        [InlineData("SELECT JSON_ARRAY(LANGUAGE ABSENT ON NULL) FROM t;")]
        [InlineData("SELECT JSON_OBJECT(ABSENT:ABSENT ABSENT ON NULL) FROM t;")]
        [InlineData("CREATE SEQUENCE dbo.s;")]
        [InlineData("CREATE SEQUENCE dbo.s AS INT START WITH -10 INCREMENT BY 2 MINVALUE -10 MAXVALUE 100 CYCLE CACHE 20;")]
        [InlineData("CREATE SEQUENCE dbo.s AS DECIMAL(20,0) NO MINVALUE NO MAXVALUE NO CYCLE NO CACHE;")]
        [InlineData("CREATE SEQUENCE dbo.s CACHE;")]
        [InlineData("CREATE SEQUENCE dbo.s CACHE 20 MINVALUE 0 MAXVALUE 100;")]
        [InlineData("CREATE SEQUENCE dbo.s INCREMENT BY -1 START WITH -1 AS INT;")]
        [InlineData("ALTER SEQUENCE dbo.s;")]
        [InlineData("ALTER SEQUENCE dbo.s RESTART;")]
        [InlineData("ALTER SEQUENCE dbo.s RESTART WITH -5 INCREMENT BY -1 NO CACHE NO CYCLE;")]
        [InlineData("ALTER SEQUENCE dbo.s NO MINVALUE NO MAXVALUE CACHE;")]
        [InlineData("DROP SEQUENCE dbo.s, dbo.s2;")]
        [InlineData("DROP SEQUENCE IF EXISTS dbo.s;")]
        [InlineData("SELECT NEXT VALUE FOR dbo.s;")]
        [InlineData("SELECT NEXT VALUE FOR dbo.s OVER (ORDER BY id) FROM dbo.t;")]
        [InlineData("CREATE TABLE dbo.t (id int DEFAULT (NEXT VALUE FOR dbo.s));")]
        [InlineData("CREATE TABLE dbo.t (id int PRIMARY KEY, vf datetime2 GENERATED ALWAYS AS ROW START NOT NULL, vt datetime2 GENERATED ALWAYS AS ROW END NOT NULL, PERIOD FOR SYSTEM_TIME(vf, vt)) WITH (SYSTEM_VERSIONING = ON);")]
        [InlineData("CREATE TABLE dbo.t (id int PRIMARY KEY, vf datetime2 GENERATED ALWAYS AS ROW START NOT NULL, vt datetime2 GENERATED ALWAYS AS ROW END NOT NULL, PERIOD FOR SYSTEM_TIME(vf, vt)) WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.history, DATA_CONSISTENCY_CHECK = ON));")]
        [InlineData("CREATE TABLE dbo.t (id int PRIMARY KEY) WITH (SYSTEM_VERSIONING = OFF);")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.history, DATA_CONSISTENCY_CHECK = OFF));")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = OFF);")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (HISTORY_RETENTION_PERIOD = 1 MONTH));")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (HISTORY_RETENTION_PERIOD = 3 DAYS));")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (HISTORY_RETENTION_PERIOD = INFINITE));")]
        [InlineData("ALTER TABLE dbo.t ADD PERIOD FOR SYSTEM_TIME (vf, vt);")]
        [InlineData("ALTER TABLE dbo.t DROP PERIOD FOR SYSTEM_TIME;")]
        [InlineData("SELECT SEQUENCE FROM dbo.t;")]
        [InlineData("SELECT sequence, value, increment, minvalue, maxvalue, cache, cycle, restart, system_versioning, history_table, data_consistency_check, history_retention_period, infinite, day, days, week, weeks, month, months, year, years FROM dbo.t;")]
        [InlineData("ALTER TABLE dbo.t ADD vf datetime2 GENERATED ALWAYS AS ROW START NOT NULL, vt datetime2 GENERATED ALWAYS AS ROW END NOT NULL, PERIOD FOR SYSTEM_TIME (vf, vt);")]
        public void Parse_VerifiedSqlServerSyntax(string sql)
        {
            var parsed = ModernMsSqlGrammarExample.ParseDocument(sql, SqlDialect.SqlServer);
            parsed.IsSuccess.Should().BeTrue(parsed.Error?.ToString());
            var formatted = ModernMsSqlFormatter.TryFormat(sql);
            formatted.IsSuccess.Should().BeTrue(formatted.ErrorMessage);
            var reparsed = ModernMsSqlGrammarExample.ParseDocument(formatted.FormattedSql!, SqlDialect.SqlServer);
            reparsed.IsSuccess.Should().BeTrue(formatted.FormattedSql);
            SignificantTokens(reparsed.Document!).Should().Equal(SignificantTokens(parsed.Document!),
                (actual, expected) => string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase));
        }

        private static IEnumerable<string> SignificantTokens(SqlScriptDocument document) =>
            document.Segments.OfType<SqlBatchDocumentNode>()
                .SelectMany(batch => SignificantTokens(batch.ParseResult.ParseTree!));

        private static IEnumerable<string> SignificantTokens(ParseTreeNode node)
        {
            if (node is TerminalNode terminal)
            {
                if (terminal.Token.OriginalString != ";")
                    yield return terminal.Token.OriginalString;
                yield break;
            }

            foreach (var child in node.Children)
                foreach (var token in SignificantTokens(child))
                    yield return token;
        }

        [Theory]
        [InlineData("SELECT * FROM t WHERE a IS DISTINCT b;")]
        [InlineData("SELECT * FROM t WHERE a = ANY (1,2);")]
        [InlineData("SELECT a FROM t ORDER BY a OFFSET 1 FETCH FIRST 2 ROWS ONLY;")]
        [InlineData("INSERT INTO t DEFAULT;")]
        [InlineData("SELECT COUNT(*) FROM t HAVING;")]
        [InlineData("SELECT d AT TIME 'UTC' FROM t;")]
        [InlineData("CREATE TABLE dbo.t (id int, ValidFrom datetime2, ValidTo datetime2) PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo);")]
        [InlineData("CREATE PROCEDURE dbo.p (@a int AS SELECT @a;")]
        [InlineData("GRANT SELECT ON dbo.t TO dbo.role;")]
        [InlineData("DELETE FROM OPENQUERY('RemoteServer', 'SELECT id FROM t') WHERE id = 1;")]
        [InlineData("SELECT a,b,SUM(v) FROM t GROUP BY (a,b);")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY GROUPING SETS (GROUPING SETS(a));")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY ROLLUP(a) WITH CUBE;")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY GROUPING SETS ((a)) WITH ROLLUP;")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY ALL GROUPING SETS ((a));")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY CUBE();")]
        [InlineData("SELECT SUM(v) FROM t GROUP BY GROUPING SETS ();")]
        [InlineData("SELECT SUM(a) IGNORE NULLS OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT dbo.Foo(a) IGNORE NULLS OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT LAG(a) IGNORE OVER (ORDER BY b) FROM t;")]
        [InlineData("SELECT SUM(a) OVER (ROWS UNBOUNDED PRECEDING) FROM t;")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w (ORDER BY a);")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (ORDER BY a),;")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (ORDER BY a) WHERE b>0;")]
        [InlineData("SELECT SUM(a) OVER w FROM t WINDOW w AS (ROWS UNBOUNDED PRECEDING);")]
        [InlineData("SELECT JSON_OBJECT('a',1);")]
        [InlineData("SELECT JSON_OBJECT('a':);")]
        [InlineData("SELECT JSON_OBJECT('a':1,);")]
        [InlineData("SELECT JSON_ARRAY(1,);")]
        [InlineData("SELECT JSON_ARRAY(1 NULL ON);")]
        [InlineData("SELECT JSON_ARRAY(1 ABSENT NULL);")]
        [InlineData("SELECT JSON_ARRAY(1 NULL ON NULL ABSENT ON NULL);")]
        [InlineData("SELECT JSON_ARRAY('a':1);")]
        [InlineData("SELECT JSON_OBJECT('x':1 RETURNING json);")]
        [InlineData("CREATE SEQUENCE dbo.s START 1;")]
        [InlineData("CREATE SEQUENCE dbo.s INCREMENT 2;")]
        [InlineData("CREATE SEQUENCE dbo.s CACHE ON;")]
        [InlineData("ALTER SEQUENCE dbo.s AS INT;")]
        [InlineData("ALTER SEQUENCE dbo.s START WITH 2;")]
        [InlineData("DROP SEQUENCE;")]
        [InlineData("SELECT NEXT bogus FOR dbo.s;")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = MAYBE);")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = OFF (HISTORY_TABLE = dbo.h));")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE dbo.h));")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (DATA_CONSISTENCY_CHECK = MAYBE));")]
        [InlineData("ALTER TABLE dbo.t SET (SYSTEM_VERSIONING = ON (HISTORY_RETENTION_PERIOD = DAYS));")]
        public void Parse_RejectsMalformedSqlServerSyntax(string sql)
        {
            ModernMsSqlGrammarExample.ParseDocument(sql, SqlDialect.SqlServer)
                .IsSuccess.Should().BeFalse(sql);
        }
    }
}
