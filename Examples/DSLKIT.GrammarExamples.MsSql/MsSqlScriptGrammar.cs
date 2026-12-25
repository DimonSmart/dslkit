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
            var script = gb.Rule("Script");
            var statementList = gb.Rule("StatementList");
            var statementListOpt = gb.Rule("StatementListOpt");
            var statementSeparator = gb.Rule("StatementSeparator");
            var statementSeparatorList = gb.Rule("StatementSeparatorList");
            var statement = gb.Rule("Statement");
            var statementNoLeadingWith = gb.Rule("StatementNoLeadingWith");
            var implicitStatementNoLeadingWith = gb.Rule("ImplicitStatementNoLeadingWith");
            var leadingWithStatement = gb.Rule("LeadingWithStatement");
            var queryStatement = gb.Rule("QueryStatement");
            var queryStatementNoLeadingWith = gb.Rule("QueryStatementNoLeadingWith");
            var implicitQueryStatementNoLeadingWith = gb.Rule("ImplicitQueryStatementNoLeadingWith");
            var withXmlNamespacesClause = gb.Rule("WithXmlNamespacesClause");
            var xmlNamespaceItemList = gb.Rule("XmlNamespaceItemList");
            var xmlNamespaceItem = gb.Rule("XmlNamespaceItem");
            var withClause = gb.Rule("WithClause");
            var cteDefinitionList = gb.Rule("CteDefinitionList");
            var cteDefinition = gb.Rule("CteDefinition");
            var updateStatement = gb.Rule("UpdateStatement");
            var insertStatement = gb.Rule("InsertStatement");
            var deleteStatement = gb.Rule("DeleteStatement");
            var queryExpression = gb.Rule("QueryExpression");
            var implicitQueryExpression = gb.Rule("ImplicitQueryExpression");
            var optionClause = gb.Rule("OptionClause");
            var expression = gb.Rule("Expression");
            var contextualIdentifierTerm = gb.Rule("ContextualIdentifierTerm");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var strictQualifiedName = gb.Rule("StrictQualifiedName");
            var qualifiedName = gb.Rule("QualifiedName");
            var graphColumnRef = context.GraphColumnRefTerminal;
            var cteIdentifierTerm = gb.Rule("CteIdentifierTerm");
            var cteIdentifierList = gb.Rule("CteIdentifierList");
            var xmlNamespaceAliasTerm = gb.Rule("XmlNamespaceAliasTerm");

            script.OneOf(
                statementList,
                Seq(statementList, statementSeparatorList),
                Seq(statementSeparatorList, statementList),
                Seq(statementSeparatorList, statementList, statementSeparatorList),
                statementSeparatorList,
                EmptyTerm.Empty);
            statementList.OneOf(
                statement,
                Seq(statementList, statementSeparatorList, statement),
                Seq(statementList, implicitStatementNoLeadingWith));
            statementListOpt.OneOf(
                EmptyTerm.Empty,
                statementList,
                Seq(statementList, statementSeparatorList));
            statementSeparatorList.Repeat(OneOrMore(statementSeparator));
            statementSeparator.OneOf(";");
            statement.OneOf(statementNoLeadingWith, leadingWithStatement);
            statementNoLeadingWith.OneOf([.. statementNoLeadingWithAlternatives]);
            implicitStatementNoLeadingWith.OneOf([.. implicitStatementNoLeadingWithAlternatives]);
            var leadingWithAlternatives = new List<object>
            {
                Seq(withClause, queryExpression),
                Seq(withClause, queryExpression, optionClause),
                Seq(withClause, updateStatement),
                Seq(withClause, insertStatement),
                Seq(withClause, deleteStatement),
                Seq(withXmlNamespacesClause, updateStatement),
                Seq(withXmlNamespacesClause, insertStatement),
                Seq(withXmlNamespacesClause, deleteStatement),
                Seq(withXmlNamespacesClause, queryStatement)
            };
            leadingWithAlternatives.AddRange(additionalWithClauseLeadingAlternatives);
            leadingWithStatement.OneOf([.. leadingWithAlternatives]);

            queryStatement.OneOf(
                queryExpression,
                Seq(withClause, queryExpression));
            queryStatementNoLeadingWith.OneOf(queryExpression);
            implicitQueryStatementNoLeadingWith.OneOf(implicitQueryExpression);

            withXmlNamespacesClause.CanBe("WITH", "XMLNAMESPACES", "(", xmlNamespaceItemList, ")");
            xmlNamespaceItemList.Repeat(SeparatedBy(",", xmlNamespaceItem));
            xmlNamespaceAliasTerm.OneOf(strictIdentifierTerm);
            xmlNamespaceItem.CanBe(expression, "AS", xmlNamespaceAliasTerm);
            xmlNamespaceItem.CanBe("DEFAULT", expression);

            withClause.CanBe("WITH", cteDefinitionList);
            cteDefinitionList.Repeat(SeparatedBy(",", cteDefinition));
            cteIdentifierTerm.OneOf(strictIdentifierTerm);
            cteIdentifierList.Repeat(SeparatedBy(",", cteIdentifierTerm));
            cteDefinition.CanBe(cteIdentifierTerm, Optional("(", cteIdentifierList, ")"), "AS", "(", queryExpression, ")");

            strictQualifiedName.Repeat(SeparatedBy(".", strictIdentifierTerm));
            strictQualifiedName.CanBe(strictQualifiedName, ".", ".", strictIdentifierTerm);
            qualifiedName.Repeat(SeparatedBy(".", contextualIdentifierTerm));
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                qualifiedName.CanBe(qualifiedName, ".", graphColumnRef);
            }

            qualifiedName.CanBe(qualifiedName, ".", ".", contextualIdentifierTerm);
        }
    }
}
