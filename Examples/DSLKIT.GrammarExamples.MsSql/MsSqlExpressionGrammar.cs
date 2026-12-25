using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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

            gb.Rule(BooleanOrExpression)
                .CanBe(BooleanAndExpression)
                .Or(BooleanOrExpression, "OR", BooleanAndExpression);

            gb.Rule(BooleanAndExpression)
                .CanBe(BooleanNotExpression)
                .Or(BooleanAndExpression, "AND", BooleanNotExpression);

            gb.Rule(BooleanNotExpression)
                .CanBe(BooleanPrimary)
                .Or("NOT", BooleanNotExpression);

            gb.Rule(BooleanPrimary)
                .CanBe("(", SearchCondition, ")")
                .Or(AdditiveExpression, ComparisonOperator, AdditiveExpression)
                .Or(
                    AdditiveExpression, Optional("NOT"), "LIKE", AdditiveExpression,
                    Optional("ESCAPE", AdditiveExpression))
                .Or(AdditiveExpression, Optional("NOT"), "IN", InPredicateValue)
                .Or(AdditiveExpression, "IS", Optional("NOT"), "NULL")
                .Or(AdditiveExpression, Optional("NOT"), "BETWEEN", AdditiveExpression, "AND", AdditiveExpression)
                .Or("EXISTS", "(", QueryExpression, ")");
            if (hasGraphExtensions)
            {
                gb.Rule(BooleanPrimary).CanBe("MATCH", "(", MatchGraphPattern, ")");
            }

            gb.Rule(InPredicateValue).CanBe("(", Choice(ExpressionList, QueryExpression), ")");

            gb.Rule(ComparisonOperator)
                .CanBe("=")
                .Or("<>")
                .Or("!=")
                .Or("<")
                .Or("<=")
                .Or(">")
                .Or(">=");

            gb.Rule(AdditiveExpression)
                .CanBe(MultiplicativeExpression)
                .Or(AdditiveExpression, Choice("+", "-", "&", "|", "^"), MultiplicativeExpression);

            gb.Rule(MultiplicativeExpression)
                .CanBe(UnaryExpression)
                .Or(MultiplicativeExpression, Choice("*", "/", "%"), UnaryExpression);

            gb.Rule(UnaryExpression)
                .CanBe(CollateExpression)
                .Or(Choice("+", "-", "~"), UnaryExpression);

            gb.Rule(CollateExpression)
                .CanBe(PrimaryExpression)
                .Or(CollateExpression, "COLLATE", StrictIdentifierTerm);

            gb.Rule(PrimaryExpression)
                .CanBe(Literal)
                .Or(UnicodeStringLiteral)
                .Or(VariableReference);
            if (hasGraphExtensions)
            {
                gb.Rule(PrimaryExpression).CanBe(graphColumnRef);
            }
            gb.Rule(PrimaryExpression)
                .CanBe(QualifiedName)
                .Or(FunctionCall, Optional(OverClause))
                .Or(FunctionCall, GraphWithinGroupClause)
                .Or("CAST", "(", Expression, "AS", TypeSpec, ")")
                .Or("(", Choice(Expression, QueryExpression), ")")
                .Or(CaseExpression)
                .Or("LANGUAGE", PrimaryExpression);

            gb.Rule(FunctionCall)
                .CanBe(QualifiedName, "(", Optional("*"), ")")
                .Or(QualifiedName, "(", Optional("DISTINCT"), FunctionArgumentList, ")")
                .Or(QualifiedName, "(", "ALL", FunctionArgumentList, ")")
                .Or(QualifiedName, "(", FunctionArgumentList, ",", "*", ",", FunctionArgumentList, ")")
                .Or(QualifiedName, ".", ContextualIdentifierTerm, "(", Optional(FunctionArgumentList), ")")
                .Or(VariableReference, ".", ContextualIdentifierTerm, "(", Optional(FunctionArgumentList), ")")
                .Or(Choice("LEFT", "RIGHT", "COALESCE", "NULLIF"), "(", FunctionArgumentList, ")")
                .Or("IIF", "(", IifArgumentList, ")")
                .Or("UPDATE", "(", FunctionArgumentList, ")")
                .Or("NEXT", ContextualIdentifierTerm, "FOR", QualifiedName)
                .Or("OPENROWSET", "(", OpenRowsetBulk, ")");
            gb.Rule(OpenRowsetBulk).CanBe("BULK", Expression, ",", OpenRowsetBulkOptionList);
            gb.Rule(OpenRowsetBulkOptionList).Repeat(SeparatedBy(",", OpenRowsetBulkOption));
            gb.Rule(OpenRowsetBulkOption).OneOf("SINGLE_BLOB", "SINGLE_CLOB", "SINGLE_NCLOB");
            gb.Rule(OpenRowsetBulkOption)
                .CanBe(
                    Choice(
                    "DATA_SOURCE", "CODEPAGE", "DATAFILETYPE", "FORMAT", "FORMATFILE", "FORMATFILE_DATA_SOURCE",
                    "FIELDTERMINATOR", "FIELDQUOTE", "ROWTERMINATOR", "FIRSTROW", "LASTROW", "MAXERRORS",
                    "ERRORFILE", "ERRORFILE_DATA_SOURCE", "ROWS_PER_BATCH"),
                    "=", NamedOptionValue)
                .Or("ORDER", "(", CreateTableKeyColumnList, ")");
            gb.Rule(FunctionArgumentList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(IifArgumentList).CanBe(SearchCondition, ",", Expression, ",", Expression);
            if (hasGraphExtensions)
            {
                gb.Rule(GraphWithinGroupClause).CanBe("WITHIN", "GROUP", "(", "GRAPH", "PATH", ")");
            }
            gb.Rule(GraphWithinGroupClause).CanBe("WITHIN", "GROUP", "(", "ORDER", "BY", OrderItemList, ")");

            gb.Rule(OverClause).CanBe("OVER", "(", OverSpec, ")");
            gb.Rule(OverPartitionClause).CanBe("PARTITION", "BY", ExpressionList);
            gb.Rule(OverFrameExtentOpt).OneOf(
                EmptyTerm.Empty,
                Seq("ROWS", FrameClause),
                Seq("RANGE", FrameClause));
            gb.Rule(OverOrderClause).CanBe("ORDER", "BY", OrderItemList, OverFrameExtentOpt);
            gb.Rule(OverSpec).OneOf(
                EmptyTerm.Empty,
                OverPartitionClause,
                OverOrderClause,
                Seq(OverPartitionClause, OverOrderClause));

            gb.Rule(FrameClause)
                .CanBe(FrameBoundary)
                .Or("BETWEEN", FrameBoundary, "AND", FrameBoundary);

            gb.Rule(FrameBoundary)
                .CanBe("UNBOUNDED", Choice("PRECEDING", "FOLLOWING"))
                .Or("CURRENT", "ROW")
                .Or(number, Choice("PRECEDING", "FOLLOWING"));

            gb.Rule(Literal)
                .CanBe(number)
                .Or(stringLiteral)
                .Or("NULL");
            gb.Rule(UnicodeStringLiteral).CanBe("N", stringLiteral);
            gb.Rule(VariableReference).CanBe(variable);

            gb.Rule(CaseExpression)
                .CanBe("CASE", CaseWhenList, Optional("ELSE", Expression), "END")
                .Or("CASE", Expression, CaseWhenList, Optional("ELSE", Expression), "END");
            gb.Rule(CaseWhenList).Repeat(OneOrMore(CaseWhen));
            gb.Rule(CaseWhen).CanBe("WHEN", Choice(SearchCondition, Expression), "THEN", Expression);

            gb.Rule(ExpressionList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(GroupingSetList).Repeat(SeparatedBy(",", GroupingSet));
            gb.Rule(GroupingSet)
                .CanBe("(", ExpressionList, ")")
                .Or("(", ")");
            gb.Rule(ContextualIdentifierList).Repeat(SeparatedBy(",", ContextualIdentifierTerm));

            gb.Rule(StrictIdentifierTerm).OneOf(
                identifier,
                bracketIdentifier,
                quotedIdentifier,
                tempIdentifier,
                sqlcmdVariable);
            gb.Rule(ContextualIdentifierTerm).OneOf(StrictIdentifierTerm);
            gb.Rule(ContextualIdentifierTerm).OneOf(
                "TYPE",
                "OPENQUERY",
                "OPENROWSET",
                "BINARY",
                "XML",
                "JSON",
                "MAX",
                "AUTO",
                "PATH",
                "SIZE",
                "STATISTICS",
                "AT",
                "NEXT",
                "ROWS",
                "OBJECT",
                "SCHEMA",
                "FUNCTION",
                "LOGIN",
                "DEFAULT",
                "PARTITION",
                "COLUMN",
                "CONSTRAINT",
                "HASH",
                "USER",
                "ROLE",
                "MERGE",
                "AFTER",
                "SERVER",
                "INSTEAD",
                "SCOPED",
                "CONFIGURATION",
                "CLEAR",
                "SCHEMABINDING",
                "CURRENT",
                "PARTITIONS",
                "NAME",
                "FILENAME",
                "LOOP",
                "EXTERNAL",
                "LOG",
                "PAGE",
                "N",
                "WAITFOR",
                "BULK",
                "CURSOR",
                "DELAY",
                "TIME",
                "LOGIN",
                "PASSWORD",
                "READ_ONLY",
                "ALL",
                "DATA_SOURCE",
                "SOURCE",
                "TARGET",
                "RESUME",
                "INDEX",
                "MASKED",
                "ENCRYPTED",
                "CLUSTERED",
                "NONCLUSTERED",
                "COLUMNSTORE",
                "INCLUDE",
                "MATCHED",
                "GOTO",
                "USER",
                "TYPE",
                "EXTERNAL",
                "ROWCOUNT",
                "PAGECOUNT",
                "MASTER",
                "EDGE",
                "NODE",
                "PREDICT",
                "MODEL",
                "NATIVE",
                "SCHEMABINDING",
                "DISTRIBUTED",
                "DATA",
                "SECURITY",
                "POLICY",
                "FILTER",
                "PREDICATE",
                "BLOCK",
                "GROUPING",
                "SETS",
                "PIVOT",
                "UNPIVOT",
                "LABEL",
                "LANGUAGE",
                "GENERATED",
                "ALWAYS",
                "HIDDEN",
                "TRANSACTION_ID",
                "SEQUENCE_NUMBER",
                "WINDOWS",
                "PROVIDER",
                "CERTIFICATE",
                "ASYMMETRIC",
                "SID",
                "DEFAULT_DATABASE",
                "DEFAULT_LANGUAGE",
                "CHECK_EXPIRATION",
                "CHECK_POLICY",
                "CREDENTIAL",
                "HASHED",
                "MUST_CHANGE",
                "OBJECT_ID",
                "SINGLE_BLOB",
                "SINGLE_CLOB",
                "SINGLE_NCLOB",
                "CODEPAGE",
                "DATAFILETYPE",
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
                "ROWS_PER_BATCH",
                "SECONDS",
                "MINUTES",
                "GRAPH");
        }
    }
}
