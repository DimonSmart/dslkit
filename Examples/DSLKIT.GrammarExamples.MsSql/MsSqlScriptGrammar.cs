using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;
using System.Collections.Generic;
using DSLKIT.SpecialTerms;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlScriptGrammar
    {
        public static void Build(
            MsSqlGrammarContext context,
            IReadOnlyCollection<object> additionalWithClauseLeadingAlternatives,
            IReadOnlyCollection<object> statementNoLeadingWithAlternatives,
            IReadOnlyCollection<object> implicitStatementNoLeadingWithAlternatives)
        {
            var gb = context.Gb;

            var graphColumnRef = context.GraphColumnRefTerminal;

            gb.Rule(Script).OneOf(
                StatementList,
                Seq(StatementList, StatementSeparatorList),
                Seq(StatementSeparatorList, StatementList),
                Seq(StatementSeparatorList, StatementList, StatementSeparatorList),
                StatementSeparatorList,
                EmptyTerm.Empty);
            gb.Rule(StatementList).OneOf(
                Statement,
                Seq(StatementList, StatementSeparatorList, Statement),
                Seq(StatementList, ImplicitStatementNoLeadingWith));
            gb.Rule(StatementListOpt).OneOf(
                EmptyTerm.Empty,
                StatementList,
                Seq(StatementList, StatementSeparatorList));
            gb.Rule(StatementSeparatorList).Repeat(OneOrMore(StatementSeparator));
            gb.Rule(StatementSeparator).OneOf(";");
            gb.Rule(Statement).OneOf(StatementNoLeadingWith, LeadingWithStatement);
            gb.Rule(StatementNoLeadingWith).OneOf([.. statementNoLeadingWithAlternatives]);
            gb.Rule(ImplicitStatementNoLeadingWith).OneOf([.. implicitStatementNoLeadingWithAlternatives]);
            var leadingWithAlternatives = new List<object>
            {
                Seq(WithClause, QueryExpression),
                Seq(WithClause, QueryExpression, OptionClause),
                Seq(WithClause, UpdateStatement),
                Seq(WithClause, InsertStatement),
                Seq(WithClause, DeleteStatement),
                Seq(WithXmlNamespacesClause, UpdateStatement),
                Seq(WithXmlNamespacesClause, InsertStatement),
                Seq(WithXmlNamespacesClause, DeleteStatement),
                Seq(WithXmlNamespacesClause, QueryStatement)
            };
            leadingWithAlternatives.AddRange(additionalWithClauseLeadingAlternatives);
            gb.Rule(LeadingWithStatement).OneOf([.. leadingWithAlternatives]);

            gb.Rule(QueryStatement).OneOf(
                QueryExpression,
                Seq(WithClause, QueryExpression));
            gb.Rule(QueryStatementNoLeadingWith).OneOf(QueryExpression);
            gb.Rule(ImplicitQueryStatementNoLeadingWith).OneOf(ImplicitQueryExpression);

            gb.Rule(WithXmlNamespacesClause).CanBe("WITH", "XMLNAMESPACES", "(", XmlNamespaceItemList, ")");
            gb.Rule(XmlNamespaceItemList).Repeat(SeparatedBy(",", XmlNamespaceItem));
            gb.Rule(XmlNamespaceAliasTerm).OneOf(StrictIdentifierTerm);
            gb.Rule(XmlNamespaceItem)
                .CanBe(Expression, "AS", XmlNamespaceAliasTerm)
                .Or("DEFAULT", Expression);

            gb.Rule(WithClause).CanBe("WITH", CteDefinitionList);
            gb.Rule(CteDefinitionList).Repeat(SeparatedBy(",", CteDefinition));
            gb.Rule(CteIdentifierTerm).OneOf(StrictIdentifierTerm);
            gb.Rule(CteIdentifierList).Repeat(SeparatedBy(",", CteIdentifierTerm));
            gb.Rule(CteDefinition).CanBe(CteIdentifierTerm, Optional("(", CteIdentifierList, ")"), "AS", "(", QueryExpression, ")");

            gb.Rule(StrictQualifiedName).Repeat(SeparatedBy(".", StrictIdentifierTerm));
            gb.Rule(StrictQualifiedName).CanBe(StrictQualifiedName, ".", ".", StrictIdentifierTerm);
            gb.Rule(QualifiedName).Repeat(SeparatedBy(".", ContextualIdentifierTerm));
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                gb.Rule(QualifiedName).CanBe(QualifiedName, ".", graphColumnRef);
            }

            gb.Rule(QualifiedName).CanBe(QualifiedName, ".", ".", ContextualIdentifierTerm);
        }
    }
}
