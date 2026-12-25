using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;
namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlTableSourceGrammar
    {
        public static void Build(MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var forPathStart = context.ForPathStartTerminal;
            var forSystemTimeStart = context.ForSystemTimeStartTerminal;
            var hasGraphExtensions = context.HasFeature(MsSqlDialectFeatures.GraphExtensions);
            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(TableSourceColumnIdentifierTerm).CanBe(Choice(StrictIdentifierTerm, "NAME"));
            gb.Rule(TableSourceAliasTerm).CanBe(Choice(TableSourceColumnIdentifierTerm, "SOURCE", "TARGET"));
            gb.Rule(TableSourceColumnAliasList).Repeat(SeparatedBy(",", TableSourceColumnIdentifierTerm));

            var alias = Seq(Choice("AS", Seq()), TableSourceAliasTerm);
            var optionalAlias = Optional(alias);

            gb.Rule(TableSourceList).Repeat(SeparatedBy(",", TableSource));
            gb.Rule(TableSource).OneOf([TableFactor], [TableSource, JoinPart]);
            gb.Rule(TableFactor).CanBe(QualifiedName, optionalAlias);
            if (hasGraphExtensions)
            {
                gb.Rule(TableFactor).CanBe(QualifiedName, forPathStart, "PATH", Optional(TableSourceAliasTerm));
            }
            gb.Rule(TableFactor).OneOf(
                [QualifiedName, optionalAlias, "WITH", Parens(TableHintLimitedList)],
                [QualifiedName, TemporalClause, optionalAlias]);
            gb.Rule(TemporalClause).CanBe(
                forSystemTimeStart, "SYSTEM_TIME",
                Choice(
                    Seq("AS", "OF", AdditiveExpression),
                    "ALL",
                    Seq("BETWEEN", AdditiveExpression, "AND", AdditiveExpression),
                    Seq("FROM", AdditiveExpression, "TO", AdditiveExpression),
                    Seq("CONTAINED", "IN", Parens(AdditiveExpression, ",", AdditiveExpression))));
            gb.Rule(TableFactor).OneOf(
                [VariableReference, optionalAlias], [FunctionCall, optionalAlias],
                [FunctionCall, alias, Parens(TableSourceColumnAliasList)], [OpenJsonCall, optionalAlias],
                [Parens(QueryExpression), alias],
                [Parens(QueryExpression), alias, Parens(TableSourceColumnAliasList)],
                [Parens(QueryExpression), alias, "PIVOT", Parens(PivotClause), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), alias, "PIVOT", Parens(PivotClause), TableSourceAliasTerm],
                [QualifiedName, optionalAlias, "PIVOT", Parens(PivotClause), "AS", TableSourceAliasTerm],
                [QualifiedName, optionalAlias, "PIVOT", Parens(PivotClause), TableSourceAliasTerm]);
            gb.Rule(PivotClause).CanBe(FunctionCall, "FOR", TableSourceColumnIdentifierTerm, "IN", Parens(PivotValueList));
            gb.Rule(PivotValueList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(TableFactor).OneOf(
                [Parens(QueryExpression), alias, "UNPIVOT", Parens(UnpivotClause), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), alias, "UNPIVOT", Parens(UnpivotClause), TableSourceAliasTerm],
                [QualifiedName, optionalAlias, "UNPIVOT", Parens(UnpivotClause), "AS", TableSourceAliasTerm],
                [QualifiedName, optionalAlias, "UNPIVOT", Parens(UnpivotClause), TableSourceAliasTerm]);
            gb.Rule(UnpivotClause).CanBe(
                TableSourceColumnIdentifierTerm, "FOR", TableSourceColumnIdentifierTerm, "IN",
                Parens(UnpivotColumnList));
            gb.Rule(UnpivotColumnList).Repeat(SeparatedBy(",", TableSourceColumnIdentifierTerm));
            gb.Rule(TableFactor).OneOf(
                [Parens("VALUES", RowValueList), alias],
                [Parens("VALUES", RowValueList), alias, Parens(TableSourceColumnAliasList)],
                [Parens(TableSource), optionalAlias]);

            gb.Rule(OpenJsonCall).CanBe("OPENJSON", Parens(FunctionArgumentList), Optional(OpenJsonWithClause));
            gb.Rule(OpenJsonWithClause).CanBe("WITH", Parens(OpenJsonColumnList));
            gb.Rule(OpenJsonColumnList).Repeat(SeparatedBy(",", OpenJsonColumnDef));
            gb.Rule(OpenJsonColumnDef).CanBe(TableSourceColumnIdentifierTerm, TypeSpec);
            gb.Rule(OpenJsonPath).CanBe(Choice(stringLiteral, UnicodeStringLiteral));
            gb.Rule(OpenJsonColumnDef).CanBe(
                TableSourceColumnIdentifierTerm, TypeSpec,
                Choice(OpenJsonPath, Seq(Optional(OpenJsonPath), "AS", "JSON")));

            gb.Rule(JoinPart).OneOf(
                [Optional(JoinType), "JOIN", TableFactor, "ON", SearchCondition],
                ["CROSS", Choice("JOIN", "APPLY"), TableFactor], ["OUTER", "APPLY", TableFactor]);

            gb.Rule(JoinType)
                .CanBe("INNER", Optional(Choice("HASH", "LOOP", "MERGE")))
                .Or(Choice("LEFT", "RIGHT"), Choice(Seq(), "OUTER", "HASH", Seq("OUTER", "HASH")))
                .Or("FULL", Optional("OUTER"));
        }
    }
}
