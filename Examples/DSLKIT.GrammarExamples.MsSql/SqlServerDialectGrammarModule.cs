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

        public override IReadOnlyCollection<object> CreateLeadingWithStatementAlternatives(SqlDialectGrammarModuleContext context)
        {
            var extensionPoints = context.ExtensionPoints;
            var gb = context.GrammarContext.Gb;
            return [Seq(extensionPoints.WithClause, extensionPoints.MergeStatement)];
        }

        public override void RegisterStatements(MsSqlStatementRegistry statementRegistry, SqlDialectGrammarModuleContext context)
        {
            var grammarContext = context.GrammarContext;
            var extensionPoints = context.ExtensionPoints;

            statementRegistry.Add(extensionPoints.BulkInsertStatement);
            statementRegistry.Add(extensionPoints.CreateSecurityPolicyStatement);
            statementRegistry.Add(extensionPoints.AlterSecurityPolicyStatement);
            statementRegistry.Add(extensionPoints.MergeStatement);

            if (grammarContext.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                statementRegistry.Add(extensionPoints.CreateTableAsSelectStatement);
            }

            if (grammarContext.HasFeature(MsSqlDialectFeatures.ExternalObjects))
            {
                statementRegistry.Add(extensionPoints.CreateExternalTableStatement);
                statementRegistry.Add(extensionPoints.CreateExternalDataSourceStatement);
            }
        }

        public override void Apply(SqlDialectGrammarModuleContext context)
        {
            var grammarContext = context.GrammarContext;
            var gb = grammarContext.Gb;
            var extensionPoints = context.ExtensionPoints;

            gb.Rule(extensionPoints.CreateViewHead).CanBe("CREATE", "VIEW");
            gb.Rule(extensionPoints.CreateViewHead).CanBe("CREATE", "OR", "ALTER", "VIEW");
            gb.Rule(extensionPoints.CreateViewHead).CanBe("ALTER", "VIEW");

            gb.Rule("FunctionCall").CanBe("::", gb.Rule("QualifiedName"), "(", ")");
            gb.Rule("FunctionCall").CanBe("::", gb.Rule("QualifiedName"), "(", gb.Rule("FunctionArgumentList"), ")");

            MsSqlExtensionsGrammar.BuildBulkInsertGrammar(
                gb,
                extensionPoints.BulkInsertOptionList,
                gb.Rule("QualifiedName"),
                gb.Rule("Expression"),
                gb.Rule("NamedOptionValue"),
                gb.Rule("CreateTableKeyColumnList"));

            if (grammarContext.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                MsSqlExtensionsGrammar.BuildGraphGrammar(
                    gb,
                    gb.Rule("MatchGraphPattern"),
                    extensionPoints.MatchGraphPath,
                    extensionPoints.MatchGraphStep,
                    extensionPoints.MatchGraphStepChain,
                    extensionPoints.MatchGraphShortestPath,
                    extensionPoints.MatchGraphShortestPathBody,
                    gb.Rule("StrictIdentifierTerm"),
                    grammarContext.NumberTerminal);
            }

            if (grammarContext.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                MsSqlExtensionsGrammar.BuildSynapseGrammar(
                    gb,
                    gb.Rule("FunctionCall"),
                    extensionPoints.PredictArgList,
                    extensionPoints.PredictArg,
                    gb.Rule("StrictIdentifierTerm"),
                    gb.Rule("Expression"));
            }

            MsSqlExtensionsGrammar.BuildSecurityPolicyGrammar(
                gb,
                extensionPoints.CreateSecurityPolicyStatement,
                extensionPoints.AlterSecurityPolicyStatement,
                extensionPoints.SecurityPolicyClauseList,
                extensionPoints.SecurityPolicyClause,
                extensionPoints.SecurityPolicyOptionList,
                extensionPoints.SecurityPolicyOption,
                extensionPoints.SecurityPolicyOptionName,
                gb.Rule("FunctionCall"),
                gb.Rule("QualifiedName"));

            if (grammarContext.HasFeature(MsSqlDialectFeatures.ExternalObjects))
            {
                MsSqlExtensionsGrammar.BuildExternalObjectGrammar(
                    gb,
                    extensionPoints.CreateExternalTableStatement,
                    extensionPoints.ExternalTableOptionList,
                    extensionPoints.CreateExternalDataSourceStatement,
                    extensionPoints.ExternalDataSourceOptionList,
                    gb.Rule("QualifiedName"),
                    gb.Rule("StrictIdentifierTerm"),
                    extensionPoints.CreateTableElementList,
                    gb.Rule("NamedOptionValue"));
            }
        }
    }
}
