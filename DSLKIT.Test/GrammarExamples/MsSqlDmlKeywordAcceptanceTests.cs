using System;
using System.Collections.Generic;
using DSLKIT.GrammarExamples.MsSql;
using FluentAssertions;
using Xunit;

namespace DSLKIT.Test.GrammarExamples
{
    public partial class MsSqlModernGrammarExampleTests
    {
        // SQL Server 2022 treats these four words as contextual, not reserved.
        public static IEnumerable<object[]> DmlKeywordAcceptanceCases()
        {
            string[] contexts =
            [
                "DELETE FROM {0};",
                "DELETE FROM {0} WITH (ROWLOCK);",
                "DELETE FROM dbo.{0};",
                "DELETE {0} FROM dbo.Orders AS {0};",
                "INSERT INTO {0} (Id) VALUES (1);",
                "INSERT INTO dbo.Orders ({0}) VALUES (1);",
                "DELETE FROM dbo.Orders OUTPUT deleted.Id INTO {0};",
                "DELETE FROM dbo.Orders OUTPUT deleted.Id INTO @out ({0});",
                "DELETE FROM dbo.Orders WHERE CURRENT OF {0};"
            ];
            foreach (var template in contexts)
            {
                foreach (var keyword in new[] { "NAME", "SOURCE", "TARGET", "POLICY" })
                {
                    yield return new object[] { string.Format(template, keyword), true };
                    yield return new object[] { string.Format(template, "[" + keyword + "]"), true };
                    yield return new object[] { string.Format(template, "\"" + keyword + "\""), true };
                }
            }
        }

        [Theory]
        [MemberData(nameof(DmlKeywordAcceptanceCases))]
        public void ParseScript_ShouldAcceptContextualDmlIdentifiers(string sql, bool accepted)
        {
            var parsed = ModernMsSqlGrammarExample.ParseBatch(sql);
            parsed.IsSuccess.Should().Be(accepted,
                $"SQL Server 2022 {(accepted ? "accepted" : "rejected")} '{sql}'");
        }
    }
}
