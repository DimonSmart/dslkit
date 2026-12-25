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

            gb.Rule(TableSourceColumnIdentifierTerm)
                .CanBe(gb.Rule(StrictIdentifierTerm))
                .CanBe("NAME");
            gb.Rule(TableSourceAliasTerm)
                .CanBe(TableSourceColumnIdentifierTerm)
                .CanBe(Choice("SOURCE", "TARGET"));
            gb.Rule(TableSourceColumnAliasList).Repeat(SeparatedBy(",", TableSourceColumnIdentifierTerm));

            gb.Rule(TableSourceList).Repeat(SeparatedBy(",", TableSource));
            gb.Rule(TableSource).OneOf([TableFactor], [TableSource, JoinPart]);
            gb.Rule(TableFactor).OneOf(
                [QualifiedName, Optional("AS", TableSourceAliasTerm)], [QualifiedName, TableSourceAliasTerm]);
            if (hasGraphExtensions)
            {
                gb.Rule(TableFactor).CanBe(QualifiedName, forPathStart, "PATH", Optional(TableSourceAliasTerm));
            }
            gb.Rule(TableFactor)
                .CanBe(QualifiedName, Optional("AS", TableSourceAliasTerm), "WITH", Parens(TableHintLimitedList))
                .Or(QualifiedName, TableSourceAliasTerm, "WITH", Parens(TableHintLimitedList))
                .Or(QualifiedName, TemporalClause, Optional("AS", TableSourceAliasTerm))
                .Or(QualifiedName, TemporalClause, TableSourceAliasTerm);
            gb.Rule(TemporalClause).CanBe(
                forSystemTimeStart, "SYSTEM_TIME",
                Choice(
                    Seq("AS", "OF", AdditiveExpression),
                    "ALL",
                    Seq("BETWEEN", AdditiveExpression, "AND", AdditiveExpression),
                    Seq("FROM", AdditiveExpression, "TO", AdditiveExpression),
                    Seq("CONTAINED", "IN", Parens(AdditiveExpression, ",", AdditiveExpression))));
            gb.Rule(TableFactor).OneOf(
                [VariableReference, Optional("AS", TableSourceAliasTerm)],
                [VariableReference, TableSourceAliasTerm], [FunctionCall, Optional("AS", TableSourceAliasTerm)],
                [FunctionCall, TableSourceAliasTerm],
                [FunctionCall, "AS", TableSourceAliasTerm, Parens(TableSourceColumnAliasList)],
                [FunctionCall, TableSourceAliasTerm, Parens(TableSourceColumnAliasList)],
                [OpenJsonCall, Optional("AS", TableSourceAliasTerm)], [OpenJsonCall, TableSourceAliasTerm],
                [Parens(QueryExpression), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), TableSourceAliasTerm],
                [Parens(QueryExpression), "AS", TableSourceAliasTerm, Parens(TableSourceColumnAliasList)],
                [Parens(QueryExpression), TableSourceAliasTerm, Parens(TableSourceColumnAliasList)],
                [Parens(QueryExpression), "AS", TableSourceAliasTerm, "PIVOT", Parens(PivotClause), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), TableSourceAliasTerm, "PIVOT", Parens(PivotClause), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), "AS", TableSourceAliasTerm, "PIVOT", Parens(PivotClause), TableSourceAliasTerm],
                [Parens(QueryExpression), TableSourceAliasTerm, "PIVOT", Parens(PivotClause), TableSourceAliasTerm],
                [QualifiedName, Optional("AS", TableSourceAliasTerm), "PIVOT", Parens(PivotClause), "AS", TableSourceAliasTerm],
                [QualifiedName, TableSourceAliasTerm, "PIVOT", Parens(PivotClause), "AS", TableSourceAliasTerm],
                [QualifiedName, Optional("AS", TableSourceAliasTerm), "PIVOT", Parens(PivotClause), TableSourceAliasTerm],
                [QualifiedName, TableSourceAliasTerm, "PIVOT", Parens(PivotClause), TableSourceAliasTerm]);
            gb.Rule(PivotClause).CanBe(FunctionCall, "FOR", TableSourceColumnIdentifierTerm, "IN", Parens(PivotValueList));
            gb.Rule(PivotValueList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(TableFactor).OneOf(
                [Parens(QueryExpression), "AS", TableSourceAliasTerm, "UNPIVOT", Parens(UnpivotClause), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), TableSourceAliasTerm, "UNPIVOT", Parens(UnpivotClause), "AS", TableSourceAliasTerm],
                [Parens(QueryExpression), "AS", TableSourceAliasTerm, "UNPIVOT", Parens(UnpivotClause), TableSourceAliasTerm],
                [Parens(QueryExpression), TableSourceAliasTerm, "UNPIVOT", Parens(UnpivotClause), TableSourceAliasTerm],
                [QualifiedName, Optional("AS", TableSourceAliasTerm), "UNPIVOT", Parens(UnpivotClause), "AS", TableSourceAliasTerm],
                [QualifiedName, TableSourceAliasTerm, "UNPIVOT", Parens(UnpivotClause), "AS", TableSourceAliasTerm],
                [QualifiedName, Optional("AS", TableSourceAliasTerm), "UNPIVOT", Parens(UnpivotClause), TableSourceAliasTerm],
                [QualifiedName, TableSourceAliasTerm, "UNPIVOT", Parens(UnpivotClause), TableSourceAliasTerm]);
            gb.Rule(UnpivotClause).CanBe(
                TableSourceColumnIdentifierTerm, "FOR", TableSourceColumnIdentifierTerm, "IN",
                Parens(UnpivotColumnList));
            gb.Rule(UnpivotColumnList).Repeat(SeparatedBy(",", TableSourceColumnIdentifierTerm));
            gb.Rule(TableFactor)
                .CanBe(Parens("VALUES", RowValueList), "AS", TableSourceAliasTerm)
                .Or(Parens("VALUES", RowValueList), TableSourceAliasTerm)
                .Or(Parens("VALUES", RowValueList), "AS", TableSourceAliasTerm, Parens(TableSourceColumnAliasList))
                .Or(Parens("VALUES", RowValueList), TableSourceAliasTerm, Parens(TableSourceColumnAliasList))
                .Or(Parens(TableSource), Optional("AS", TableSourceAliasTerm))
                .Or(Parens(TableSource), TableSourceAliasTerm);

            gb.Rule(OpenJsonCall).CanBe("OPENJSON", Parens(FunctionArgumentList), Optional(OpenJsonWithClause));
            gb.Rule(OpenJsonWithClause).CanBe("WITH", Parens(OpenJsonColumnList));
            gb.Rule(OpenJsonColumnList).Repeat(SeparatedBy(",", OpenJsonColumnDef));
            gb.Rule(OpenJsonColumnDef).CanBe(TableSourceColumnIdentifierTerm, TypeSpec);
            gb.Rule(OpenJsonPath)
                .CanBe(stringLiteral)
                .Or(UnicodeStringLiteral);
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
