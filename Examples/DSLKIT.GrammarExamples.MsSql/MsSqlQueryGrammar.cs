using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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
            gb.Rule(ImplicitQueryIntersectExpression)
                .CanBe(QuerySpecification)
                .Or(ImplicitQueryIntersectExpression, "INTERSECT", QueryPrimary);
            gb.Rule(QueryExpression).CanBe(QueryUnionExpression, QueryExpressionTail);
            gb.Rule(QueryUnionExpression)
                .CanBe(QueryIntersectExpression)
                .Or(QueryUnionExpression, SetOperator, QueryIntersectExpression);
            gb.Rule(QueryIntersectExpression)
                .CanBe(QueryPrimary)
                .Or(QueryIntersectExpression, "INTERSECT", QueryPrimary);

            gb.Rule(SetOperator)
                .CanBe("UNION")
                .Or("UNION", "ALL")
                .OneOf("EXCEPT");

            gb.Rule(QueryExpressionTail).CanBe(QueryExpressionOrderByAndOffsetOpt, QueryExpressionForOpt, QueryExpressionOptionOpt);
            gb.Rule(QueryExpressionOrderByAndOffsetOpt)
                .CanBe(Optional(OrderByClause))
                .Or(OrderByClause, OffsetFetchClause);
            gb.Rule(QueryExpressionForOpt).CanBe(Optional(ForClause));
            gb.Rule(QueryExpressionOptionOpt).CanBe(Optional(OptionClause));
            gb.Rule(QueryPrimary)
                .CanBe(QuerySpecification)
                .Or("(", QueryExpression, ")");

            gb.Rule(ForClause)
                .CanBe("FOR", "BROWSE")
                .Or("FOR", "JSON", ForJsonMode, Optional(",", ForJsonOptionList))
                .Or("FOR", "XML", ForXmlMode, Optional(",", ForXmlOptionList));

            gb.Rule(ForJsonMode).OneOf("AUTO", "PATH", "NONE");

            gb.Rule(ForJsonOptionList).Repeat(SeparatedBy(",", ForJsonOption));
            gb.Rule(ForJsonOption).OneOf("WITHOUT_ARRAY_WRAPPER", "INCLUDE_NULL_VALUES", "ROOT");
            gb.Rule(ForJsonOption).CanBe("ROOT", "(", Expression, ")");

            gb.Rule(ForXmlMode)
                .CanBe("AUTO")
                .Or(Choice("PATH", "RAW"), Optional("(", Expression, ")"))
                .Or("EXPLICIT");

            gb.Rule(ForXmlOptionList).Repeat(SeparatedBy(",", ForXmlOption));
            gb.Rule(ForXmlOption)
                .CanBe("TYPE")
                .Or("XMLDATA")
                .Or("XMLSCHEMA", Optional("(", Expression, ")"))
                .Or("ELEMENTS", Optional(Choice("XSINIL", "ABSENT")))
                .Or("ROOT", Optional("(", Expression, ")"))
                .Or("BINARY", "BASE64")
                .Or("WITHOUT_ARRAY_WRAPPER");

            gb.Rule(SelectCorePrefix).OneOf(
                EmptyTerm.Empty,
                SetQuantifier,
                TopClause,
                Seq(SetQuantifier, TopClause));
            gb.Rule(SelectCoreTail).OneOf(
                EmptyTerm.Empty,
                Seq("FROM", TableSourceList),
                SelectCoreIntoClause);
            gb.Rule(SelectCoreIntoClause).CanBe("INTO", QualifiedName, Optional("FROM", TableSourceList));
            gb.Rule(SelectCore).CanBe("SELECT", SelectCorePrefix, SelectList, SelectCoreTail);

            gb.Rule(QuerySpecificationWhereClause).CanBe("WHERE", SearchCondition);
            gb.Rule(QuerySpecificationHavingOpt).CanBe(Optional("HAVING", SearchCondition));
            gb.Rule(QuerySpecificationGroupByWithOpt).OneOf(
                EmptyTerm.Empty,
                Seq("WITH", "ROLLUP"),
                Seq("WITH", "CUBE"));
            gb.Rule(QuerySpecificationGroupByExpressionList).CanBe(ExpressionList, QuerySpecificationGroupByWithOpt);
            gb.Rule(QuerySpecificationGroupByGroupingSets).CanBe("GROUPING", "SETS", "(", GroupingSetList, ")");
            gb.Rule(QuerySpecificationGroupByClause).OneOf(
                Seq("GROUP", "BY", QuerySpecificationGroupByExpressionList, QuerySpecificationHavingOpt),
                Seq("GROUP", "BY", QuerySpecificationGroupByGroupingSets, QuerySpecificationHavingOpt));
            gb.Rule(QuerySpecification).OneOf(
                SelectCore,
                Seq(SelectCore, QuerySpecificationWhereClause),
                Seq(SelectCore, QuerySpecificationGroupByClause),
                Seq(SelectCore, QuerySpecificationWhereClause, QuerySpecificationGroupByClause));

            gb.Rule(SetQuantifier).OneOf("ALL", "DISTINCT");

            gb.Rule(TopClauseTail).OneOf(
                EmptyTerm.Empty,
                "PERCENT",
                Seq("WITH", "TIES"),
                Seq("PERCENT", "WITH", "TIES"));
            gb.Rule(TopClause).CanBe("TOP", TopValue, TopClauseTail);
            gb.Rule(TopValue)
                .CanBe(number)
                .Or("(", Expression, ")");

            gb.Rule(SelectList).CanBe(SelectItemList);
            gb.Rule(SelectItemList).Repeat(SeparatedBy(",", SelectItem));
            gb.Rule(QueryAliasTerm).OneOf(StrictIdentifierTerm);
            gb.Rule(SelectItem)
                .CanBe("*")
                .Or(Expression, "AS", Choice(QueryAliasTerm, stringLiteral))
                .Or(Expression, Choice(QueryAliasTerm, stringLiteral))
                .Or(Expression)
                .Or(QualifiedName, ".", "*")
                .Or(VariableReference, Choice("=", CompoundAssignOp), Expression);
        }
    }
}
