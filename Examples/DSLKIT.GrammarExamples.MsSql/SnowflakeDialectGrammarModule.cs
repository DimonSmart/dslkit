using static DSLKIT.Terminals.GrammarPatterns;
using System.Collections.Generic;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal sealed class SnowflakeDialectGrammarModule : SqlDialectGrammarModule
    {
        public override SqlDialect Dialect => SqlDialect.Snowflake;

        public override MsSqlDialectFeatures DefaultFeatures => MsSqlDialectFeatures.SnowflakeCompat;

        public override MsSqlDialectFeatures NormalizeFeatures(MsSqlDialectFeatures dialectFeatures)
        {
            return MsSqlDialectFeatures.SnowflakeCompat;
        }

        public override IReadOnlyCollection<object> CreateLeadingWithStatementAlternatives(SqlDialectGrammarModuleContext context)
        {
            return [];
        }

        public override void RegisterStatements(MsSqlStatementRegistry statementRegistry, SqlDialectGrammarModuleContext context)
        {
        }

        public override void Apply(SqlDialectGrammarModuleContext context)
        {
            var gb = context.GrammarContext.Gb;
            var extensionPoints = context.ExtensionPoints;

            gb.Rule(extensionPoints.CreateViewHead).CanBe("CREATE", "OR", "REPLACE", "VIEW");
            gb.Rule("QuerySpecificationQualifyOpt").CanBe("QUALIFY", gb.Rule("SearchCondition"));
            gb.Rule("CollateExpression").CanBe(gb.Rule("CollateExpression"), "::", gb.Rule("TypeSpec"));

            gb.Rule(gb.Rule("QuerySpecification")).OneOf(
                Seq(gb.Rule("SelectCore"), gb.Rule("QuerySpecificationQualifyOpt")),
                Seq(gb.Rule("SelectCore"), gb.Rule("QuerySpecificationWhereClause"), gb.Rule("QuerySpecificationQualifyOpt")),
                Seq(gb.Rule("SelectCore"), gb.Rule("QuerySpecificationGroupByClause"), gb.Rule("QuerySpecificationQualifyOpt")),
                Seq(
                    gb.Rule("SelectCore"),
                    gb.Rule("QuerySpecificationWhereClause"),
                    gb.Rule("QuerySpecificationGroupByClause"),
                    gb.Rule("QuerySpecificationQualifyOpt")));
        }
    }
}
