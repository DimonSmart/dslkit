using static DSLKIT.Terminals.GrammarPatterns;
namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlTableSourceGrammar
    {
        public static void Build(MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var additiveExpression = gb.Rule("AdditiveExpression");
            var expression = gb.Rule("Expression");
            var functionArgumentList = gb.Rule("FunctionArgumentList");
            var functionCall = gb.Rule("FunctionCall");
            var insertColumnList = gb.Rule("InsertColumnList");
            var joinPart = gb.Rule("JoinPart");
            var joinType = gb.Rule("JoinType");
            var openJsonCall = gb.Rule("OpenJsonCall");
            var openJsonColumnDef = gb.Rule("OpenJsonColumnDef");
            var openJsonColumnList = gb.Rule("OpenJsonColumnList");
            var openJsonPath = gb.Rule("OpenJsonPath");
            var openJsonWithClause = gb.Rule("OpenJsonWithClause");
            var pivotClause = gb.Rule("PivotClause");
            var pivotValueList = gb.Rule("PivotValueList");
            var qualifiedName = gb.Rule("QualifiedName");
            var queryExpression = gb.Rule("QueryExpression");
            var rowValueList = gb.Rule("RowValueList");
            var searchCondition = gb.Rule("SearchCondition");
            var tableFactor = gb.Rule("TableFactor");
            var tableHintLimitedList = gb.Rule("TableHintLimitedList");
            var tableSource = gb.Rule("TableSource");
            var tableSourceList = gb.Rule("TableSourceList");
            var temporalClause = gb.Rule("TemporalClause");
            var typeSpec = gb.Rule("TypeSpec");
            var unicodeStringLiteral = gb.Rule("UnicodeStringLiteral");
            var unpivotClause = gb.Rule("UnpivotClause");
            var unpivotColumnList = gb.Rule("UnpivotColumnList");
            var variableReference = gb.Rule("VariableReference");
            var forPathStart = context.ForPathStartTerminal;
            var forSystemTimeStart = context.ForSystemTimeStartTerminal;
            var hasGraphExtensions = context.HasFeature(MsSqlDialectFeatures.GraphExtensions);
            var stringLiteral = context.StringLiteralTerminal;
            var tableSourceColumnIdentifierTerm = gb.Rule("TableSourceColumnIdentifierTerm");
            var tableSourceAliasTerm = gb.Rule("TableSourceAliasTerm");
            var tableSourceColumnAliasList = gb.Rule("TableSourceColumnAliasList");

            tableSourceColumnIdentifierTerm
                .CanBe(gb.Rule("StrictIdentifierTerm"))
                .OneOf("NAME");
            tableSourceAliasTerm
                .CanBe(tableSourceColumnIdentifierTerm)
                .OneOf("SOURCE", "TARGET");
            tableSourceColumnAliasList.Repeat(SeparatedBy(",", tableSourceColumnIdentifierTerm));

            tableSourceList.Repeat(SeparatedBy(",", tableSource));
            tableSource.CanBe(tableFactor);
            tableSource.CanBe(tableSource, joinPart);
            tableFactor.CanBe(qualifiedName, Optional("AS", tableSourceAliasTerm));
            tableFactor.CanBe(qualifiedName, tableSourceAliasTerm);
            if (hasGraphExtensions)
            {
                tableFactor.CanBe(qualifiedName, forPathStart, "PATH", Optional(tableSourceAliasTerm));
            }
            tableFactor.CanBe(qualifiedName, Optional("AS", tableSourceAliasTerm), "WITH", "(", tableHintLimitedList, ")");
            tableFactor.CanBe(qualifiedName, tableSourceAliasTerm, "WITH", "(", tableHintLimitedList, ")");
            tableFactor.CanBe(qualifiedName, temporalClause, Optional("AS", tableSourceAliasTerm));
            tableFactor.CanBe(qualifiedName, temporalClause, tableSourceAliasTerm);
            temporalClause.OneOf(
                Seq(forSystemTimeStart, "SYSTEM_TIME", "AS", "OF", additiveExpression),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "ALL"),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "BETWEEN", additiveExpression, "AND", additiveExpression),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "FROM", additiveExpression, "TO", additiveExpression),
                Seq(forSystemTimeStart, "SYSTEM_TIME", "CONTAINED", "IN", "(", additiveExpression, ",", additiveExpression, ")"));
            tableFactor.CanBe(variableReference, Optional("AS", tableSourceAliasTerm));
            tableFactor.CanBe(variableReference, tableSourceAliasTerm);
            tableFactor.CanBe(functionCall, Optional("AS", tableSourceAliasTerm));
            tableFactor.CanBe(functionCall, tableSourceAliasTerm);
            tableFactor.CanBe(functionCall, "AS", tableSourceAliasTerm, "(", tableSourceColumnAliasList, ")");
            tableFactor.CanBe(functionCall, tableSourceAliasTerm, "(", tableSourceColumnAliasList, ")");
            tableFactor.CanBe(openJsonCall, Optional("AS", tableSourceAliasTerm));
            tableFactor.CanBe(openJsonCall, tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", "AS", tableSourceAliasTerm, "(", tableSourceColumnAliasList, ")");
            tableFactor.CanBe("(", queryExpression, ")", tableSourceAliasTerm, "(", tableSourceColumnAliasList, ")");
            tableFactor.CanBe("(", queryExpression, ")", "AS", tableSourceAliasTerm, "PIVOT", "(", pivotClause, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", tableSourceAliasTerm, "PIVOT", "(", pivotClause, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", "AS", tableSourceAliasTerm, "PIVOT", "(", pivotClause, ")", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", tableSourceAliasTerm, "PIVOT", "(", pivotClause, ")", tableSourceAliasTerm);
            tableFactor.CanBe(
                qualifiedName, Optional("AS", tableSourceAliasTerm), "PIVOT", "(", pivotClause, ")", "AS",
                tableSourceAliasTerm);
            tableFactor.CanBe(qualifiedName, tableSourceAliasTerm, "PIVOT", "(", pivotClause, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe(qualifiedName, Optional("AS", tableSourceAliasTerm), "PIVOT", "(", pivotClause, ")", tableSourceAliasTerm);
            tableFactor.CanBe(qualifiedName, tableSourceAliasTerm, "PIVOT", "(", pivotClause, ")", tableSourceAliasTerm);
            pivotClause.CanBe(functionCall, "FOR", tableSourceColumnIdentifierTerm, "IN", "(", pivotValueList, ")");
            pivotValueList.Repeat(SeparatedBy(",", expression));
            tableFactor.CanBe("(", queryExpression, ")", "AS", tableSourceAliasTerm, "UNPIVOT", "(", unpivotClause, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", tableSourceAliasTerm, "UNPIVOT", "(", unpivotClause, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", "AS", tableSourceAliasTerm, "UNPIVOT", "(", unpivotClause, ")", tableSourceAliasTerm);
            tableFactor.CanBe("(", queryExpression, ")", tableSourceAliasTerm, "UNPIVOT", "(", unpivotClause, ")", tableSourceAliasTerm);
            tableFactor.CanBe(
                qualifiedName, Optional("AS", tableSourceAliasTerm), "UNPIVOT", "(", unpivotClause, ")", "AS",
                tableSourceAliasTerm);
            tableFactor.CanBe(qualifiedName, tableSourceAliasTerm, "UNPIVOT", "(", unpivotClause, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe(qualifiedName, Optional("AS", tableSourceAliasTerm), "UNPIVOT", "(", unpivotClause, ")", tableSourceAliasTerm);
            tableFactor.CanBe(qualifiedName, tableSourceAliasTerm, "UNPIVOT", "(", unpivotClause, ")", tableSourceAliasTerm);
            unpivotClause.CanBe(tableSourceColumnIdentifierTerm, "FOR", tableSourceColumnIdentifierTerm, "IN", "(", unpivotColumnList, ")");
            unpivotColumnList.Repeat(SeparatedBy(",", tableSourceColumnIdentifierTerm));
            tableFactor.CanBe("(", "VALUES", rowValueList, ")", "AS", tableSourceAliasTerm);
            tableFactor.CanBe("(", "VALUES", rowValueList, ")", tableSourceAliasTerm);
            tableFactor.CanBe("(", "VALUES", rowValueList, ")", "AS", tableSourceAliasTerm, "(", tableSourceColumnAliasList, ")");
            tableFactor.CanBe("(", "VALUES", rowValueList, ")", tableSourceAliasTerm, "(", tableSourceColumnAliasList, ")");
            tableFactor.CanBe("(", tableSource, ")", Optional("AS", tableSourceAliasTerm));
            tableFactor.CanBe("(", tableSource, ")", tableSourceAliasTerm);

            openJsonCall.CanBe("OPENJSON", "(", functionArgumentList, ")", Optional(openJsonWithClause));
            openJsonWithClause.CanBe("WITH", "(", openJsonColumnList, ")");
            openJsonColumnList.Repeat(SeparatedBy(",", openJsonColumnDef));
            openJsonColumnDef.CanBe(tableSourceColumnIdentifierTerm, typeSpec);
            openJsonPath.CanBe(stringLiteral);
            openJsonPath.CanBe(unicodeStringLiteral);
            openJsonColumnDef.CanBe(tableSourceColumnIdentifierTerm, typeSpec, openJsonPath);
            openJsonColumnDef.CanBe(tableSourceColumnIdentifierTerm, typeSpec, Optional(openJsonPath), "AS", "JSON");

            joinPart.CanBe(Optional(joinType), "JOIN", tableFactor, "ON", searchCondition);
            joinPart.CanBe("CROSS", Choice("JOIN", "APPLY"), tableFactor);
            joinPart.CanBe("OUTER", "APPLY", tableFactor);

            joinType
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
