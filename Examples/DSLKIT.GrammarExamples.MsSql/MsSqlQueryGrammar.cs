using static DSLKIT.Terminals.GrammarPatterns;
using DSLKIT.SpecialTerms;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlQueryGrammar
    {
        public static void Build(MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var expression = gb.Rule("Expression");
            var expressionList = gb.Rule("ExpressionList");
            var forClause = gb.Rule("ForClause");
            var forJsonMode = gb.Rule("ForJsonMode");
            var forJsonOption = gb.Rule("ForJsonOption");
            var forJsonOptionList = gb.Rule("ForJsonOptionList");
            var forXmlMode = gb.Rule("ForXmlMode");
            var forXmlOption = gb.Rule("ForXmlOption");
            var forXmlOptionList = gb.Rule("ForXmlOptionList");
            var groupingSetList = gb.Rule("GroupingSetList");
            var implicitQueryExpression = gb.Rule("ImplicitQueryExpression");
            var implicitQueryIntersectExpression = gb.Rule("ImplicitQueryIntersectExpression");
            var implicitQueryUnionExpression = gb.Rule("ImplicitQueryUnionExpression");
            var optionClause = gb.Rule("OptionClause");
            var orderByClause = gb.Rule("OrderByClause");
            var offsetFetchClause = gb.Rule("OffsetFetchClause");
            var qualifiedName = gb.Rule("QualifiedName");
            var queryExpression = gb.Rule("QueryExpression");
            var queryExpressionForOpt = gb.Rule("QueryExpressionForOpt");
            var queryExpressionOptionOpt = gb.Rule("QueryExpressionOptionOpt");
            var queryExpressionOrderByAndOffsetOpt = gb.Rule("QueryExpressionOrderByAndOffsetOpt");
            var queryExpressionTail = gb.Rule("QueryExpressionTail");
            var queryIntersectExpression = gb.Rule("QueryIntersectExpression");
            var queryPrimary = gb.Rule("QueryPrimary");
            var querySpecification = gb.Rule("QuerySpecification");
            var querySpecificationGroupByClause = gb.Rule("QuerySpecificationGroupByClause");
            var querySpecificationGroupByExpressionList = gb.Rule("QuerySpecificationGroupByExpressionList");
            var querySpecificationGroupByGroupingSets = gb.Rule("QuerySpecificationGroupByGroupingSets");
            var querySpecificationGroupByWithOpt = gb.Rule("QuerySpecificationGroupByWithOpt");
            var querySpecificationHavingOpt = gb.Rule("QuerySpecificationHavingOpt");
            var querySpecificationWhereClause = gb.Rule("QuerySpecificationWhereClause");
            var queryUnionExpression = gb.Rule("QueryUnionExpression");
            var searchCondition = gb.Rule("SearchCondition");
            var selectCore = gb.Rule("SelectCore");
            var selectCoreIntoClause = gb.Rule("SelectCoreIntoClause");
            var selectCorePrefix = gb.Rule("SelectCorePrefix");
            var selectCoreTail = gb.Rule("SelectCoreTail");
            var selectItem = gb.Rule("SelectItem");
            var selectItemList = gb.Rule("SelectItemList");
            var selectList = gb.Rule("SelectList");
            var setOperator = gb.Rule("SetOperator");
            var setQuantifier = gb.Rule("SetQuantifier");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var tableSourceList = gb.Rule("TableSourceList");
            var topClause = gb.Rule("TopClause");
            var topClauseTail = gb.Rule("TopClauseTail");
            var topValue = gb.Rule("TopValue");
            var variableReference = gb.Rule("VariableReference");
            var compoundAssignOp = gb.Rule("CompoundAssignOp");
            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;
            var queryAliasTerm = gb.Rule("QueryAliasTerm");

            implicitQueryExpression.CanBe(implicitQueryUnionExpression, queryExpressionTail);
            implicitQueryUnionExpression.CanBe(implicitQueryIntersectExpression);
            implicitQueryUnionExpression.CanBe(implicitQueryUnionExpression, setOperator, queryIntersectExpression);
            implicitQueryIntersectExpression.CanBe(querySpecification);
            implicitQueryIntersectExpression.CanBe(implicitQueryIntersectExpression, "INTERSECT", queryPrimary);
            queryExpression.CanBe(queryUnionExpression, queryExpressionTail);
            queryUnionExpression.CanBe(queryIntersectExpression);
            queryUnionExpression.CanBe(queryUnionExpression, setOperator, queryIntersectExpression);
            queryIntersectExpression.CanBe(queryPrimary);
            queryIntersectExpression.CanBe(queryIntersectExpression, "INTERSECT", queryPrimary);

            setOperator
                .CanBe("UNION")
                .Or("UNION", "ALL")
                .OneOf("EXCEPT");

            queryExpressionTail.CanBe(queryExpressionOrderByAndOffsetOpt, queryExpressionForOpt, queryExpressionOptionOpt);
            queryExpressionOrderByAndOffsetOpt.CanBe(Optional(orderByClause));
            queryExpressionOrderByAndOffsetOpt.CanBe(orderByClause, offsetFetchClause);
            queryExpressionForOpt.CanBe(Optional(forClause));
            queryExpressionOptionOpt.CanBe(Optional(optionClause));
            queryPrimary.CanBe(querySpecification);
            queryPrimary.CanBe("(", queryExpression, ")");

            forClause
                .CanBe("FOR", "BROWSE")
                .Or("FOR", "JSON", forJsonMode, Optional(",", forJsonOptionList))
                .Or("FOR", "XML", forXmlMode, Optional(",", forXmlOptionList));

            forJsonMode.OneOf("AUTO", "PATH", "NONE");

            forJsonOptionList.Repeat(SeparatedBy(",", forJsonOption));
            forJsonOption.OneOf("WITHOUT_ARRAY_WRAPPER", "INCLUDE_NULL_VALUES", "ROOT");
            forJsonOption.CanBe("ROOT", "(", expression, ")");

            forXmlMode
                .CanBe("AUTO")
                .Or(Choice("PATH", "RAW"), Optional("(", expression, ")"))
                .Or("EXPLICIT");

            forXmlOptionList.Repeat(SeparatedBy(",", forXmlOption));
            forXmlOption
                .CanBe("TYPE")
                .Or("XMLDATA")
                .Or("XMLSCHEMA", Optional("(", expression, ")"))
                .Or("ELEMENTS", Optional(Choice("XSINIL", "ABSENT")))
                .Or("ROOT", Optional("(", expression, ")"))
                .Or("BINARY", "BASE64")
                .Or("WITHOUT_ARRAY_WRAPPER");

            selectCorePrefix.OneOf(
                EmptyTerm.Empty,
                setQuantifier,
                topClause,
                Seq(setQuantifier, topClause));
            selectCoreTail.OneOf(
                EmptyTerm.Empty,
                Seq("FROM", tableSourceList),
                selectCoreIntoClause);
            selectCoreIntoClause.CanBe("INTO", qualifiedName, Optional("FROM", tableSourceList));
            selectCore.CanBe("SELECT", selectCorePrefix, selectList, selectCoreTail);

            querySpecificationWhereClause.CanBe("WHERE", searchCondition);
            querySpecificationHavingOpt.CanBe(Optional("HAVING", searchCondition));
            querySpecificationGroupByWithOpt.OneOf(
                EmptyTerm.Empty,
                Seq("WITH", "ROLLUP"),
                Seq("WITH", "CUBE"));
            querySpecificationGroupByExpressionList.CanBe(expressionList, querySpecificationGroupByWithOpt);
            querySpecificationGroupByGroupingSets.CanBe("GROUPING", "SETS", "(", groupingSetList, ")");
            querySpecificationGroupByClause.OneOf(
                Seq("GROUP", "BY", querySpecificationGroupByExpressionList, querySpecificationHavingOpt),
                Seq("GROUP", "BY", querySpecificationGroupByGroupingSets, querySpecificationHavingOpt));
            querySpecification.OneOf(
                selectCore,
                Seq(selectCore, querySpecificationWhereClause),
                Seq(selectCore, querySpecificationGroupByClause),
                Seq(selectCore, querySpecificationWhereClause, querySpecificationGroupByClause));

            setQuantifier.OneOf("ALL", "DISTINCT");

            topClauseTail.OneOf(
                EmptyTerm.Empty,
                "PERCENT",
                Seq("WITH", "TIES"),
                Seq("PERCENT", "WITH", "TIES"));
            topClause.CanBe("TOP", topValue, topClauseTail);
            topValue.CanBe(number);
            topValue.CanBe("(", expression, ")");

            selectList.CanBe(selectItemList);
            selectItemList.Repeat(SeparatedBy(",", selectItem));
            queryAliasTerm.OneOf(strictIdentifierTerm);
            selectItem.CanBe("*");
            selectItem.CanBe(expression, "AS", Choice(queryAliasTerm, stringLiteral));
            selectItem.CanBe(expression, Choice(queryAliasTerm, stringLiteral));
            selectItem.CanBe(expression);
            selectItem.CanBe(qualifiedName, ".", "*");
            selectItem.CanBe(variableReference, Choice("=", compoundAssignOp), expression);
        }
    }
}
