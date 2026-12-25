using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;
using DSLKIT.SpecialTerms;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlExpressionGrammar
    {
        public static void Build(MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var graphColumnRef = context.GraphColumnRefTerminal;
            var hasGraphExtensions = context.HasFeature(MsSqlDialectFeatures.GraphExtensions);
            var number = context.NumberTerminal;
            var sqlcmdVariable = context.SqlcmdVariableTerminal;
            var stringLiteral = context.StringLiteralTerminal;
            var variable = context.VariableTerminal;
            var identifier = context.IdentifierTerminal;
            var bracketIdentifier = context.BracketIdentifierTerminal;
            var quotedIdentifier = context.QuotedIdentifierTerminal;
            var tempIdentifier = context.TempIdentifierTerminal;

            gb.Rule(OrderByClause).CanBe("ORDER", "BY", OrderItemList);
            gb.Rule(OrderItemList).Repeat(SeparatedBy(",", OrderItem));
            gb.Rule(OrderItem).CanBe(Expression, Optional(Choice("ASC", "DESC")));

            gb.Rule(OffsetFetchClause).CanBe("OFFSET", Expression, "ROWS",
                Optional("FETCH", "NEXT", Expression, "ROWS", "ONLY"));

            gb.Rule(SearchCondition).CanBe(BooleanOrExpression);

            gb.Rule(Expression).CanBe(AdditiveExpression);

            gb.Rule(BooleanOrExpression).OneOf([BooleanAndExpression], [BooleanOrExpression, "OR", BooleanAndExpression]);

            gb.Rule(BooleanAndExpression).OneOf([BooleanNotExpression], [BooleanAndExpression, "AND", BooleanNotExpression]);

            gb.Rule(BooleanNotExpression).OneOf([BooleanPrimary], ["NOT", BooleanNotExpression]);

            gb.Rule(BooleanPrimary).OneOf(
                [Parens(SearchCondition)], [AdditiveExpression, ComparisonOperator, AdditiveExpression],
                [AdditiveExpression, Optional("NOT"), "LIKE", AdditiveExpression, Optional("ESCAPE", AdditiveExpression)],
                [AdditiveExpression, Optional("NOT"), "IN", InPredicateValue],
                [AdditiveExpression, "IS", Optional("NOT"), "NULL"],
                [AdditiveExpression, Optional("NOT"), "BETWEEN", AdditiveExpression, "AND", AdditiveExpression],
                ["EXISTS", Parens(QueryExpression)]);
            if (hasGraphExtensions)
            {
                gb.Rule(BooleanPrimary).CanBe("MATCH", Parens(MatchGraphPattern));
            }

            gb.Rule(InPredicateValue).CanBe(Parens(Choice(ExpressionList, QueryExpression)));

            gb.Rule(ComparisonOperator)
                .CanBe("=")
                .Or("<>")
                .Or("!=")
                .Or("<")
                .Or("<=")
                .Or(">")
                .Or(">=");

            gb.Rule(AdditiveExpression).CanBe(
                Optional(AdditiveExpression, Choice("+", "-", "&", "|", "^")), MultiplicativeExpression);

            gb.Rule(MultiplicativeExpression).OneOf(
                [UnaryExpression], [MultiplicativeExpression, Choice("*", "/", "%"), UnaryExpression]);

            gb.Rule(UnaryExpression).OneOf([CollateExpression], [Choice("+", "-", "~"), UnaryExpression]);

            gb.Rule(CollateExpression).OneOf([PrimaryExpression], [CollateExpression, "COLLATE", StrictIdentifierTerm]);

            gb.Rule(PrimaryExpression)
                .CanBe(Literal)
                .Or(UnicodeStringLiteral)
                .Or(VariableReference);
            if (hasGraphExtensions)
            {
                gb.Rule(PrimaryExpression).CanBe(graphColumnRef);
            }
            gb.Rule(PrimaryExpression).OneOf(
                [QualifiedName], [FunctionCall, Optional(OverClause)], [FunctionCall, GraphWithinGroupClause],
                ["CAST", Parens(Expression, "AS", TypeSpec)], [Parens(Choice(Expression, QueryExpression))],
                [CaseExpression], ["LANGUAGE", PrimaryExpression]);

            gb.Rule(FunctionCall).OneOf(
                [QualifiedName, Parens(Optional("*"))],
                [QualifiedName, Parens(Optional("DISTINCT"), FunctionArgumentList)],
                [QualifiedName, Parens("ALL", FunctionArgumentList)],
                [QualifiedName, Parens(FunctionArgumentList, ",", "*", ",", FunctionArgumentList)],
                [QualifiedName, ".", ContextualIdentifierTerm, Parens(Optional(FunctionArgumentList))],
                [VariableReference, ".", ContextualIdentifierTerm, Parens(Optional(FunctionArgumentList))],
                [Choice("LEFT", "RIGHT", "COALESCE", "NULLIF"), Parens(FunctionArgumentList)],
                ["IIF", Parens(IifArgumentList)], ["UPDATE", Parens(FunctionArgumentList)],
                ["NEXT", ContextualIdentifierTerm, "FOR", QualifiedName], ["OPENROWSET", Parens(OpenRowsetBulk)]);
            gb.Rule(OpenRowsetBulk).CanBe("BULK", Expression, ",", OpenRowsetBulkOptionList);
            gb.Rule(OpenRowsetBulkOptionList).Repeat(SeparatedBy(",", OpenRowsetBulkOption));
            gb.Rule(OpenRowsetBulkOption).CanBe(Choice("SINGLE_BLOB", "SINGLE_CLOB", "SINGLE_NCLOB"));
            gb.Rule(OpenRowsetBulkOption).OneOf(
                [Choice(
                        "DATA_SOURCE",
                        "CODEPAGE",
                        "DATAFILETYPE",
                        "FORMAT",
                        "FORMATFILE",
                        "FORMATFILE_DATA_SOURCE",
                        "FIELDTERMINATOR",
                        "FIELDQUOTE",
                        "ROWTERMINATOR",
                        "FIRSTROW",
                        "LASTROW",
                        "MAXERRORS",
                        "ERRORFILE",
                        "ERRORFILE_DATA_SOURCE",
                        "ROWS_PER_BATCH"), "=", NamedOptionValue],
                ["ORDER", Parens(CreateTableKeyColumnList)]);
            gb.Rule(FunctionArgumentList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(IifArgumentList).CanBe(SearchCondition, ",", Expression, ",", Expression);
            if (hasGraphExtensions)
            {
                gb.Rule(GraphWithinGroupClause).CanBe("WITHIN", "GROUP", Parens("GRAPH", "PATH"));
            }
            gb.Rule(GraphWithinGroupClause).CanBe("WITHIN", "GROUP", Parens("ORDER", "BY", OrderItemList));

            gb.Rule(OverClause).CanBe("OVER", Parens(OverSpec));
            gb.Rule(OverPartitionClause).CanBe("PARTITION", "BY", ExpressionList);
            gb.Rule(OverFrameExtentOpt).OneOf([], ["ROWS", FrameClause], ["RANGE", FrameClause]);
            gb.Rule(OverOrderClause).CanBe("ORDER", "BY", OrderItemList, OverFrameExtentOpt);
            gb.Rule(OverSpec).OneOf([], [OverPartitionClause], [OverOrderClause], [OverPartitionClause, OverOrderClause]);

            gb.Rule(FrameClause).OneOf([FrameBoundary], ["BETWEEN", FrameBoundary, "AND", FrameBoundary]);

            gb.Rule(FrameBoundary).OneOf(
                ["UNBOUNDED", Choice("PRECEDING", "FOLLOWING")], ["CURRENT", "ROW"],
                [number, Choice("PRECEDING", "FOLLOWING")]);

            gb.Rule(Literal)
                .CanBe(number)
                .Or(stringLiteral)
                .Or("NULL");
            gb.Rule(UnicodeStringLiteral).CanBe("N", stringLiteral);
            gb.Rule(VariableReference).CanBe(variable);

            gb.Rule(CaseExpression).CanBe("CASE", Optional(Expression), CaseWhenList, Optional("ELSE", Expression), "END");
            gb.Rule(CaseWhenList).Repeat(OneOrMore(CaseWhen));
            gb.Rule(CaseWhen).CanBe("WHEN", Choice(SearchCondition, Expression), "THEN", Expression);

            gb.Rule(ExpressionList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(GroupingSetList).Repeat(SeparatedBy(",", GroupingSet));
            gb.Rule(GroupingSet)
                .CanBe(Parens(ExpressionList))
                .Or(Parens());
            gb.Rule(ContextualIdentifierList).Repeat(SeparatedBy(",", ContextualIdentifierTerm));

            gb.Rule(StrictIdentifierTerm).CanBe(Choice(identifier, bracketIdentifier, quotedIdentifier, tempIdentifier, sqlcmdVariable));
            gb.Rule(ContextualIdentifierTerm).CanBe(StrictIdentifierTerm);
            gb.Rule(ContextualIdentifierTerm).OneOf(
                ["TYPE"], ["OPENQUERY"], ["OPENROWSET"], ["BINARY"], ["XML"], ["JSON"], ["MAX"], ["AUTO"], ["PATH"],
                ["SIZE"], ["STATISTICS"], ["AT"], ["NEXT"], ["ROWS"], ["OBJECT"], ["SCHEMA"], ["FUNCTION"],
                ["LOGIN"], ["DEFAULT"], ["PARTITION"], ["COLUMN"], ["CONSTRAINT"], ["HASH"], ["USER"], ["ROLE"],
                ["MERGE"], ["AFTER"], ["SERVER"], ["INSTEAD"], ["SCOPED"], ["CONFIGURATION"], ["CLEAR"],
                ["SCHEMABINDING"], ["CURRENT"], ["PARTITIONS"], ["NAME"], ["FILENAME"], ["LOOP"], ["EXTERNAL"],
                ["LOG"], ["PAGE"], ["N"], ["WAITFOR"], ["BULK"], ["CURSOR"], ["DELAY"], ["TIME"], ["LOGIN"],
                ["PASSWORD"], ["READ_ONLY"], ["ALL"], ["DATA_SOURCE"], ["SOURCE"], ["TARGET"], ["RESUME"],
                ["INDEX"], ["MASKED"], ["ENCRYPTED"], ["CLUSTERED"], ["NONCLUSTERED"], ["COLUMNSTORE"], ["INCLUDE"],
                ["MATCHED"], ["GOTO"], ["USER"], ["TYPE"], ["EXTERNAL"], ["ROWCOUNT"], ["PAGECOUNT"], ["MASTER"],
                ["EDGE"], ["NODE"], ["PREDICT"], ["MODEL"], ["NATIVE"], ["SCHEMABINDING"], ["DISTRIBUTED"],
                ["DATA"], ["SECURITY"], ["POLICY"], ["FILTER"], ["PREDICATE"], ["BLOCK"], ["GROUPING"], ["SETS"],
                ["PIVOT"], ["UNPIVOT"], ["LABEL"], ["LANGUAGE"], ["GENERATED"], ["ALWAYS"], ["HIDDEN"],
                ["TRANSACTION_ID"], ["SEQUENCE_NUMBER"], ["WINDOWS"], ["PROVIDER"], ["CERTIFICATE"], ["ASYMMETRIC"],
                ["SID"], ["DEFAULT_DATABASE"], ["DEFAULT_LANGUAGE"], ["CHECK_EXPIRATION"], ["CHECK_POLICY"],
                ["CREDENTIAL"], ["HASHED"], ["MUST_CHANGE"], ["OBJECT_ID"], ["SINGLE_BLOB"], ["SINGLE_CLOB"],
                ["SINGLE_NCLOB"], ["CODEPAGE"], ["DATAFILETYPE"], ["FORMATFILE"], ["FORMATFILE_DATA_SOURCE"],
                ["FIELDTERMINATOR"], ["FIELDQUOTE"], ["ROWTERMINATOR"], ["FIRSTROW"], ["LASTROW"], ["MAXERRORS"],
                ["ERRORFILE"], ["ERRORFILE_DATA_SOURCE"], ["ROWS_PER_BATCH"], ["SECONDS"], ["MINUTES"], ["GRAPH"]);
        }
    }
}
