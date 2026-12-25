using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;
using System.Collections.Generic;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal sealed class SqlServerDialectGrammarModule : SqlDialectGrammarModule
    {
        public override SqlDialect Dialect => SqlDialect.SqlServer;

        public override MsSqlDialectFeatures DefaultFeatures => MsSqlDialectFeatures.All;

        public override MsSqlDialectFeatures NormalizeFeatures(MsSqlDialectFeatures dialectFeatures)
        {
            return dialectFeatures & (
                MsSqlDialectFeatures.ExternalObjects |
                MsSqlDialectFeatures.SynapseExtensions |
                MsSqlDialectFeatures.GraphExtensions);
        }

        public override IReadOnlyCollection<object> CreateLeadingWithStatementAlternatives()
        {
            return [Seq(WithClause, MergeStatement)];
        }

        public override void RegisterStatements(MsSqlStatementRegistry statementRegistry, MsSqlGrammarContext context)
        {
            statementRegistry.Add(BulkInsertStatement);
            statementRegistry.Add(CreateSecurityPolicyStatement);
            statementRegistry.Add(AlterSecurityPolicyStatement);
            statementRegistry.Add(MergeStatement);

            if (context.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                statementRegistry.Add(CreateTableAsSelectStatement);
            }

            if (context.HasFeature(MsSqlDialectFeatures.ExternalObjects))
            {
                statementRegistry.Add(CreateExternalTableStatement);
                statementRegistry.Add(CreateExternalDataSourceStatement);
            }
        }

        public override void Apply(MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            gb.Rule(CreateViewHead).CanBe("CREATE", "VIEW");
            gb.Rule(CreateViewHead).CanBe("CREATE", "OR", "ALTER", "VIEW");
            gb.Rule(CreateViewHead).CanBe("ALTER", "VIEW");

            gb.Rule(FunctionCall).CanBe("::", QualifiedName, "(", ")");
            gb.Rule(FunctionCall).CanBe("::", QualifiedName, "(", FunctionArgumentList, ")");

            MsSqlExtensionsGrammar.BuildBulkInsertGrammar(gb);

            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                MsSqlExtensionsGrammar.BuildGraphGrammar(gb, context.NumberTerminal);
            }

            if (context.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                MsSqlExtensionsGrammar.BuildSynapseGrammar(gb);
            }

            MsSqlExtensionsGrammar.BuildSecurityPolicyGrammar(gb);

            if (context.HasFeature(MsSqlDialectFeatures.ExternalObjects))
            {
                MsSqlExtensionsGrammar.BuildExternalObjectGrammar(gb);
            }
        }
    }
}
