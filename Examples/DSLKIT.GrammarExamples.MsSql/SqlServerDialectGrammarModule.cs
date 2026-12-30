using static DSLKIT.GrammarExamples.MsSql.SqlRule;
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
            statementRegistry.AddRange(
                BulkInsertStatement, CreateSecurityPolicyStatement, AlterSecurityPolicyStatement,
                MergeStatement, CreateSequenceStatement, AlterSequenceStatement, DropSequenceStatement);

            if (context.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                statementRegistry.Add(CreateTableAsSelectStatement);
            }

            if (context.HasFeature(MsSqlDialectFeatures.ExternalObjects))
            {
                statementRegistry.AddRange(CreateExternalTableStatement, CreateExternalDataSourceStatement);
            }
        }

        public override void Apply(MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            gb.Rule(CreateViewHead).CanBe("CREATE", "VIEW");
            gb.Rule(CreateViewHead).CanBe("CREATE", "OR", "ALTER", "VIEW");
            gb.Rule(CreateViewHead).CanBe("ALTER", "VIEW");

            gb.Rule(FunctionCall).CanBe("::", QualifiedName, Parens());
            gb.Rule(FunctionCall).CanBe("::", QualifiedName, Parens(FunctionArgumentList));

            MsSqlExtensionsGrammar.BuildBulkInsertGrammar(gb);
            MsSqlSchemaDdlGrammar.BuildSequenceGrammar(context);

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
