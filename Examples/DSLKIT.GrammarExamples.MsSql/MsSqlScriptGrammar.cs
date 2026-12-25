using static DSLKIT.GrammarExamples.MsSql.SqlRule;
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
                [StatementList], [StatementList, StatementSeparatorList], [StatementSeparatorList, StatementList],
                [StatementSeparatorList, StatementList, StatementSeparatorList], [StatementSeparatorList], []);
            gb.Rule(StatementList).OneOf(
                [Statement], [StatementList, StatementSeparatorList, Statement],
                [StatementList, ImplicitStatementNoLeadingWith]);
            gb.Rule(StatementListOpt).OneOf([], [StatementList], [StatementList, StatementSeparatorList]);
            gb.Rule(StatementSeparatorList).Repeat(OneOrMore(StatementSeparator));
            gb.Rule(StatementSeparator).CanBe(";");
            gb.Rule(Statement).CanBe(Choice(StatementNoLeadingWith, LeadingWithStatement));
            gb.Rule(StatementNoLeadingWith).CanBe(Choice([.. statementNoLeadingWithAlternatives]));
            gb.Rule(ImplicitStatementNoLeadingWith).CanBe(Choice([.. implicitStatementNoLeadingWithAlternatives]));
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
            gb.Rule(LeadingWithStatement).CanBe(Choice([.. leadingWithAlternatives]));

            gb.Rule(QueryStatement).OneOf([QueryExpression], [WithClause, QueryExpression]);
            gb.Rule(QueryStatementNoLeadingWith).CanBe(QueryExpression);
            gb.Rule(ImplicitQueryStatementNoLeadingWith).CanBe(ImplicitQueryExpression);

            gb.Rule(WithXmlNamespacesClause).CanBe("WITH", "XMLNAMESPACES", Parens(XmlNamespaceItemList));
            gb.Rule(XmlNamespaceItemList).Repeat(SeparatedBy(",", XmlNamespaceItem));
            gb.Rule(XmlNamespaceAliasTerm).CanBe(StrictIdentifierTerm);
            gb.Rule(XmlNamespaceItem).OneOf([Expression, "AS", XmlNamespaceAliasTerm], ["DEFAULT", Expression]);

            gb.Rule(WithClause).CanBe("WITH", CteDefinitionList);
            gb.Rule(CteDefinitionList).Repeat(SeparatedBy(",", CteDefinition));
            gb.Rule(CteIdentifierTerm).CanBe(StrictIdentifierTerm);
            gb.Rule(CteIdentifierList).Repeat(SeparatedBy(",", CteIdentifierTerm));
            gb.Rule(CteDefinition).CanBe(
                CteIdentifierTerm, Optional(Parens(CteIdentifierList)), "AS", Parens(QueryExpression));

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
