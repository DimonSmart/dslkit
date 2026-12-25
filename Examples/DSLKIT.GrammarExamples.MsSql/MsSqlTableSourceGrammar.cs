using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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
                .OneOf("NAME");
            gb.Rule(TableSourceAliasTerm)
                .CanBe(TableSourceColumnIdentifierTerm)
                .OneOf("SOURCE", "TARGET");
            gb.Rule(TableSourceColumnAliasList).Repeat(SeparatedBy(",", TableSourceColumnIdentifierTerm));

            gb.Rule(TableSourceList).Repeat(SeparatedBy(",", TableSource));
            gb.Rule(TableSource)
                .CanBe(TableFactor)
                .Or(TableSource, JoinPart);
            gb.Rule(TableFactor)
                .CanBe(QualifiedName, Optional("AS", TableSourceAliasTerm))
                .Or(QualifiedName, TableSourceAliasTerm);
            if (hasGraphExtensions)
            {
                gb.Rule(TableFactor).CanBe(QualifiedName, forPathStart, "PATH", Optional(TableSourceAliasTerm));
            }
            gb.Rule(TableFactor)
                .CanBe(QualifiedName, Optional("AS", TableSourceAliasTerm), "WITH", "(", TableHintLimitedList, ")")
                .Or(QualifiedName, TableSourceAliasTerm, "WITH", "(", TableHintLimitedList, ")")
                .Or(QualifiedName, TemporalClause, Optional("AS", TableSourceAliasTerm))
                .Or(QualifiedName, TemporalClause, TableSourceAliasTerm);
            gb.Rule(TemporalClause).OneOf(
                Seq(forSystemTimeStart, "SYSTEM_TIME", "AS", "OF", AdditiveExpression),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "ALL"),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "BETWEEN", AdditiveExpression, "AND", AdditiveExpression),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "FROM", AdditiveExpression, "TO", AdditiveExpression),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "CONTAINED", "IN", "(", AdditiveExpression, ",", AdditiveExpression, ")"));
            gb.Rule(TableFactor)
                .CanBe(VariableReference, Optional("AS", TableSourceAliasTerm))
                .Or(VariableReference, TableSourceAliasTerm)
                .Or(FunctionCall, Optional("AS", TableSourceAliasTerm))
                .Or(FunctionCall, TableSourceAliasTerm)
                .Or(FunctionCall, "AS", TableSourceAliasTerm, "(", TableSourceColumnAliasList, ")")
                .Or(FunctionCall, TableSourceAliasTerm, "(", TableSourceColumnAliasList, ")")
                .Or(OpenJsonCall, Optional("AS", TableSourceAliasTerm))
                .Or(OpenJsonCall, TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", "AS", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", "AS", TableSourceAliasTerm, "(", TableSourceColumnAliasList, ")")
                .Or("(", QueryExpression, ")", TableSourceAliasTerm, "(", TableSourceColumnAliasList, ")")
                .Or("(", QueryExpression, ")", "AS", TableSourceAliasTerm, "PIVOT", "(", PivotClause, ")", "AS", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", TableSourceAliasTerm, "PIVOT", "(", PivotClause, ")", "AS", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", "AS", TableSourceAliasTerm, "PIVOT", "(", PivotClause, ")", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", TableSourceAliasTerm, "PIVOT", "(", PivotClause, ")", TableSourceAliasTerm)
                .Or(
                    QualifiedName, Optional("AS", TableSourceAliasTerm), "PIVOT", "(", PivotClause, ")", "AS",
                    TableSourceAliasTerm)
                .Or(QualifiedName, TableSourceAliasTerm, "PIVOT", "(", PivotClause, ")", "AS", TableSourceAliasTerm)
                .Or(QualifiedName, Optional("AS", TableSourceAliasTerm), "PIVOT", "(", PivotClause, ")", TableSourceAliasTerm)
                .Or(QualifiedName, TableSourceAliasTerm, "PIVOT", "(", PivotClause, ")", TableSourceAliasTerm);
            gb.Rule(PivotClause).CanBe(FunctionCall, "FOR", TableSourceColumnIdentifierTerm, "IN", "(", PivotValueList, ")");
            gb.Rule(PivotValueList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(TableFactor)
                .CanBe("(", QueryExpression, ")", "AS", TableSourceAliasTerm, "UNPIVOT", "(", UnpivotClause, ")", "AS", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", TableSourceAliasTerm, "UNPIVOT", "(", UnpivotClause, ")", "AS", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", "AS", TableSourceAliasTerm, "UNPIVOT", "(", UnpivotClause, ")", TableSourceAliasTerm)
                .Or("(", QueryExpression, ")", TableSourceAliasTerm, "UNPIVOT", "(", UnpivotClause, ")", TableSourceAliasTerm)
                .Or(
                    QualifiedName, Optional("AS", TableSourceAliasTerm), "UNPIVOT", "(", UnpivotClause, ")", "AS",
                    TableSourceAliasTerm)
                .Or(QualifiedName, TableSourceAliasTerm, "UNPIVOT", "(", UnpivotClause, ")", "AS", TableSourceAliasTerm)
                .Or(QualifiedName, Optional("AS", TableSourceAliasTerm), "UNPIVOT", "(", UnpivotClause, ")", TableSourceAliasTerm)
                .Or(QualifiedName, TableSourceAliasTerm, "UNPIVOT", "(", UnpivotClause, ")", TableSourceAliasTerm);
            gb.Rule(UnpivotClause).CanBe(TableSourceColumnIdentifierTerm, "FOR", TableSourceColumnIdentifierTerm, "IN", "(", UnpivotColumnList, ")");
            gb.Rule(UnpivotColumnList).Repeat(SeparatedBy(",", TableSourceColumnIdentifierTerm));
            gb.Rule(TableFactor)
                .CanBe("(", "VALUES", RowValueList, ")", "AS", TableSourceAliasTerm)
                .Or("(", "VALUES", RowValueList, ")", TableSourceAliasTerm)
                .Or("(", "VALUES", RowValueList, ")", "AS", TableSourceAliasTerm, "(", TableSourceColumnAliasList, ")")
                .Or("(", "VALUES", RowValueList, ")", TableSourceAliasTerm, "(", TableSourceColumnAliasList, ")")
                .Or("(", TableSource, ")", Optional("AS", TableSourceAliasTerm))
                .Or("(", TableSource, ")", TableSourceAliasTerm);

            gb.Rule(OpenJsonCall).CanBe("OPENJSON", "(", FunctionArgumentList, ")", Optional(OpenJsonWithClause));
            gb.Rule(OpenJsonWithClause).CanBe("WITH", "(", OpenJsonColumnList, ")");
            gb.Rule(OpenJsonColumnList).Repeat(SeparatedBy(",", OpenJsonColumnDef));
            gb.Rule(OpenJsonColumnDef).CanBe(TableSourceColumnIdentifierTerm, TypeSpec);
            gb.Rule(OpenJsonPath)
                .CanBe(stringLiteral)
                .Or(UnicodeStringLiteral);
            gb.Rule(OpenJsonColumnDef)
                .CanBe(TableSourceColumnIdentifierTerm, TypeSpec, OpenJsonPath)
                .Or(TableSourceColumnIdentifierTerm, TypeSpec, Optional(OpenJsonPath), "AS", "JSON");

            gb.Rule(JoinPart)
                .CanBe(Optional(JoinType), "JOIN", TableFactor, "ON", SearchCondition)
                .Or("CROSS", Choice("JOIN", "APPLY"), TableFactor)
                .Or("OUTER", "APPLY", TableFactor);

            gb.Rule(JoinType)
                .CanBe("INNER")
                .Or("INNER", "HASH")
                .Or("INNER", "LOOP")
                .Or("INNER", "MERGE")
                .Or("LEFT")
                .Or("LEFT", "OUTER")
                .Or("LEFT", "HASH")
                .Or("LEFT", "OUTER", "HASH")
                .Or("RIGHT")
                .Or("RIGHT", "OUTER")
                .Or("RIGHT", "HASH")
                .Or("RIGHT", "OUTER", "HASH")
                .Or("FULL")
                .Or("FULL", "OUTER");
        }
    }
}
