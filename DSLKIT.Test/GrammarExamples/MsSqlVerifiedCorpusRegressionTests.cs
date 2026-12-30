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
        public void Parse_RejectsMalformedSqlServerSyntax(string sql)
        {
            ModernMsSqlGrammarExample.ParseDocument(sql, SqlDialect.SqlServer)
                .IsSuccess.Should().BeFalse(sql);
        }
    }
}
