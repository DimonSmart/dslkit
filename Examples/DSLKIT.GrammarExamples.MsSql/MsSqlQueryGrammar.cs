using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;
using DSLKIT.SpecialTerms;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlQueryGrammar
    {
        public static void Build(MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(ImplicitQueryExpression).CanBe(ImplicitQueryUnionExpression, QueryExpressionTail);
            gb.Rule(ImplicitQueryUnionExpression)
                .CanBe(ImplicitQueryIntersectExpression)
                .Or(ImplicitQueryUnionExpression, SetOperator, QueryIntersectExpression);
            gb.Rule(ImplicitQueryIntersectExpression).OneOf(
                [QuerySpecification], [ImplicitQueryIntersectExpression, "INTERSECT", QueryPrimary]);
            gb.Rule(QueryExpression).CanBe(QueryUnionExpression, QueryExpressionTail);
            gb.Rule(QueryUnionExpression).Repeat(SeparatedBy(SetOperator, QueryIntersectExpression));
            gb.Rule(QueryIntersectExpression).Repeat(SeparatedBy("INTERSECT", QueryPrimary));

            gb.Rule(SetOperator).OneOf(["UNION", Optional("ALL")], ["EXCEPT"]);

            gb.Rule(QueryExpressionTail).CanBe(QueryExpressionOrderByAndOffsetOpt, QueryExpressionForOpt, QueryExpressionOptionOpt);
            gb.Rule(QueryExpressionOrderByAndOffsetOpt).CanBe(Optional(OrderByClause, Optional(OffsetFetchClause)));
            gb.Rule(QueryExpressionForOpt).CanBe(Optional(ForClause));
            gb.Rule(QueryExpressionOptionOpt).CanBe(Optional(OptionClause));
            gb.Rule(QueryPrimary)
                .CanBe(QuerySpecification)
                .Or(Parens(QueryExpression));

            gb.Rule(ForClause).OneOf(
                ["FOR", "BROWSE"], ["FOR", "JSON", ForJsonMode, Optional(",", ForJsonOptionList)],
                ["FOR", "XML", ForXmlMode, Optional(",", ForXmlOptionList)]);

            gb.Rule(ForJsonMode).CanBe(Choice("AUTO", "PATH", "NONE"));

            gb.Rule(ForJsonOptionList).Repeat(SeparatedBy(",", ForJsonOption));
            gb.Rule(ForJsonOption).CanBe(Choice("WITHOUT_ARRAY_WRAPPER", "INCLUDE_NULL_VALUES"))
                .Or("ROOT", Optional(Parens(Expression)));

            gb.Rule(ForXmlMode).OneOf(["AUTO"], [Choice("PATH", "RAW"), Optional(Parens(Expression))], ["EXPLICIT"]);

            gb.Rule(ForXmlOptionList).Repeat(SeparatedBy(",", ForXmlOption));
            gb.Rule(ForXmlOption).OneOf(
                ["TYPE"], ["XMLDATA"], ["XMLSCHEMA", Optional(Parens(Expression))],
                ["ELEMENTS", Optional(Choice("XSINIL", "ABSENT"))], ["ROOT", Optional(Parens(Expression))],
                ["BINARY", "BASE64"], ["WITHOUT_ARRAY_WRAPPER"]);

            gb.Rule(SelectCorePrefix).OneOf([], [SetQuantifier], [TopClause], [SetQuantifier, TopClause]);
            gb.Rule(SelectCoreTail).CanBe(Optional(Choice(Seq("FROM", TableSourceList), SelectCoreIntoClause)));
            gb.Rule(SelectCoreIntoClause).CanBe("INTO", QualifiedName, Optional("FROM", TableSourceList));
            gb.Rule(SelectCore).CanBe("SELECT", SelectCorePrefix, SelectList, SelectCoreTail);

            gb.Rule(QuerySpecificationWhereClause).CanBe("WHERE", SearchCondition);
            gb.Rule(QuerySpecificationHavingOpt).CanBe(Optional("HAVING", SearchCondition));
            gb.Rule(QuerySpecificationGroupByWithOpt).CanBe(Optional("WITH", Choice("ROLLUP", "CUBE")));
            gb.Rule(QuerySpecificationGroupByExpressionList).CanBe(ExpressionList, QuerySpecificationGroupByWithOpt);
            gb.Rule(QuerySpecificationGroupByGroupingSets).CanBe("GROUPING", "SETS", Parens(GroupingSetList));
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(QuerySpecificationGroupByClause).CanBe(
                    "GROUP", "BY",
                    Choice(QuerySpecificationGroupByExpressionList, QuerySpecificationGroupByGroupingSets,
                        Seq("ALL", Choice(QuerySpecificationGroupByExpressionList, GroupingSet))),
                    QuerySpecificationHavingOpt);
            }
            else
            {
                gb.Rule(GroupByItem).CanBe(Choice(GroupingRollupCube, QuerySpecificationGroupByGroupingSets, Parens()));
                gb.Rule(GroupByModernItemList).Repeat(SeparatedBy(",", Choice(Expression, GroupByItem)));
                gb.Rule(GroupByItemList).OneOf(
                    [Expression, Choice(Seq(",", GroupByItemList), QuerySpecificationGroupByWithOpt)],
                    [GroupByItem, Optional(",", GroupByModernItemList)]);
                gb.Rule(QuerySpecificationGroupByClause).CanBe(
                    "GROUP", "BY",
                    Choice(GroupByItemList, Seq("ALL", Choice(QuerySpecificationGroupByExpressionList, Parens()))),
                    QuerySpecificationHavingOpt);
            }
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(QuerySpecification).OneOf(
                    [SelectCore], [SelectCore, QuerySpecificationWhereClause],
                    [SelectCore, "HAVING", SearchCondition],
                    [SelectCore, QuerySpecificationWhereClause, "HAVING", SearchCondition],
                    [SelectCore, QuerySpecificationGroupByClause],
                    [SelectCore, QuerySpecificationWhereClause, QuerySpecificationGroupByClause]);
            }
            else
            {
                gb.Rule(WindowClause).CanBe("WINDOW", WindowDefinitionList);
                gb.Rule(WindowDefinitionList).Repeat(SeparatedBy(",", WindowDefinition));
                gb.Rule(WindowDefinition).CanBe(StrictIdentifierTerm, "AS", Parens(OverSpec));
                gb.Rule(QuerySpecification).CanBe(SelectCore, Optional(QuerySpecificationWhereClause),
                    Choice(Seq(), Seq("HAVING", SearchCondition), QuerySpecificationGroupByClause),
                    Optional(WindowClause));
            }

            gb.Rule(SetQuantifier).CanBe(Choice("ALL", "DISTINCT"));

            gb.Rule(TopClauseTail).OneOf([], ["PERCENT"], ["WITH", "TIES"], ["PERCENT", "WITH", "TIES"]);
            gb.Rule(TopClause).CanBe("TOP", TopValue, TopClauseTail);
            gb.Rule(TopValue)
                .CanBe(number)
                .Or(Parens(Expression));

            gb.Rule(SelectList).CanBe(SelectItemList);
            gb.Rule(SelectItemList).Repeat(SeparatedBy(",", SelectItem));
            gb.Rule(QueryAliasTerm).CanBe(Choice(StrictIdentifierTerm, "RESULT"));
            if (!context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
                gb.Rule(QueryAliasTerm).CanBe("WINDOW");
            gb.Rule(SelectItem).OneOf(
                ["*"], [Expression, Choice("AS", Seq()), Choice(QueryAliasTerm, stringLiteral)], [Expression],
                [QualifiedName, ".", "*"], [VariableReference, Choice("=", CompoundAssignOp), Expression],
                [Choice(QueryAliasTerm, stringLiteral), "=", Expression]);
        }
    }
}
