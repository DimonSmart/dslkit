using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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

        public override IReadOnlyCollection<object> CreateLeadingWithStatementAlternatives()
        {
            return [];
        }

        public override void RegisterStatements(MsSqlStatementRegistry statementRegistry, MsSqlGrammarContext context)
        {
        }

        public override void Apply(MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            gb.Rule(CreateViewHead).CanBe("CREATE", "OR", "REPLACE", "VIEW");
            gb.Rule(QuerySpecificationQualifyOpt).CanBe("QUALIFY", SearchCondition);
            gb.Rule(CollateExpression).CanBe(CollateExpression, "::", TypeSpec);

            gb.Rule(QuerySpecification).OneOf(
                Seq(SelectCore, QuerySpecificationQualifyOpt),
                Seq(SelectCore, QuerySpecificationWhereClause, QuerySpecificationQualifyOpt),
                Seq(SelectCore, QuerySpecificationGroupByClause, QuerySpecificationQualifyOpt),
                Seq(
                    SelectCore,
                    QuerySpecificationWhereClause,
                    QuerySpecificationGroupByClause,
                    QuerySpecificationQualifyOpt));
        }
    }
}
