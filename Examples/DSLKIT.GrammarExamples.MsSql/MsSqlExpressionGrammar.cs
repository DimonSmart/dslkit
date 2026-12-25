using static DSLKIT.Terminals.GrammarPatterns;
using DSLKIT.SpecialTerms;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlExpressionGrammar
    {
        public static void Build(MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var additiveExpression = gb.Rule("AdditiveExpression");
            var booleanAndExpression = gb.Rule("BooleanAndExpression");
            var booleanNotExpression = gb.Rule("BooleanNotExpression");
            var booleanOrExpression = gb.Rule("BooleanOrExpression");
            var booleanPrimary = gb.Rule("BooleanPrimary");
            var caseExpression = gb.Rule("CaseExpression");
            var caseWhen = gb.Rule("CaseWhen");
            var caseWhenList = gb.Rule("CaseWhenList");
            var collateExpression = gb.Rule("CollateExpression");
            var comparisonOperator = gb.Rule("ComparisonOperator");
            var createTableKeyColumnList = gb.Rule("CreateTableKeyColumnList");
            var expression = gb.Rule("Expression");
            var expressionList = gb.Rule("ExpressionList");
            var frameBoundary = gb.Rule("FrameBoundary");
            var frameClause = gb.Rule("FrameClause");
            var functionArgumentList = gb.Rule("FunctionArgumentList");
            var functionCall = gb.Rule("FunctionCall");
            var graphWithinGroupClause = gb.Rule("GraphWithinGroupClause");
            var groupingSet = gb.Rule("GroupingSet");
            var groupingSetList = gb.Rule("GroupingSetList");
            var contextualIdentifierTerm = gb.Rule("ContextualIdentifierTerm");
            var iifArgumentList = gb.Rule("IifArgumentList");
            var inPredicateValue = gb.Rule("InPredicateValue");
            var literal = gb.Rule("Literal");
            var matchGraphPattern = gb.Rule("MatchGraphPattern");
            var multiplicativeExpression = gb.Rule("MultiplicativeExpression");
            var namedOptionValue = gb.Rule("NamedOptionValue");
            var openRowsetBulk = gb.Rule("OpenRowsetBulk");
            var openRowsetBulkOption = gb.Rule("OpenRowsetBulkOption");
            var openRowsetBulkOptionList = gb.Rule("OpenRowsetBulkOptionList");
            var orderByClause = gb.Rule("OrderByClause");
            var orderItem = gb.Rule("OrderItem");
            var orderItemList = gb.Rule("OrderItemList");
            var offsetFetchClause = gb.Rule("OffsetFetchClause");
            var overClause = gb.Rule("OverClause");
            var overFrameExtentOpt = gb.Rule("OverFrameExtentOpt");
            var overOrderClause = gb.Rule("OverOrderClause");
            var overPartitionClause = gb.Rule("OverPartitionClause");
            var overSpec = gb.Rule("OverSpec");
            var primaryExpression = gb.Rule("PrimaryExpression");
            var qualifiedName = gb.Rule("QualifiedName");
            var queryExpression = gb.Rule("QueryExpression");
            var searchCondition = gb.Rule("SearchCondition");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var typeSpec = gb.Rule("TypeSpec");
            var unaryExpression = gb.Rule("UnaryExpression");
            var unicodeStringLiteral = gb.Rule("UnicodeStringLiteral");
            var variableReference = gb.Rule("VariableReference");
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
            var contextualIdentifierList = gb.Rule("ContextualIdentifierList");

            orderByClause.CanBe("ORDER", "BY", orderItemList);
            orderItemList.Repeat(SeparatedBy(",", orderItem));
            orderItem.CanBe(expression, Optional(Choice("ASC", "DESC")));

            offsetFetchClause.CanBe("OFFSET", expression, "ROWS",
                Optional("FETCH", "NEXT", expression, "ROWS", "ONLY"));

            searchCondition.CanBe(booleanOrExpression);

            expression.CanBe(additiveExpression);

            booleanOrExpression.CanBe(booleanAndExpression);
            booleanOrExpression.CanBe(booleanOrExpression, "OR", booleanAndExpression);

            booleanAndExpression.CanBe(booleanNotExpression);
            booleanAndExpression.CanBe(booleanAndExpression, "AND", booleanNotExpression);

            booleanNotExpression.CanBe(booleanPrimary);
            booleanNotExpression.CanBe("NOT", booleanNotExpression);

            booleanPrimary.CanBe("(", searchCondition, ")");
            booleanPrimary.CanBe(additiveExpression, comparisonOperator, additiveExpression);
            booleanPrimary.CanBe(
                additiveExpression, Optional("NOT"), "LIKE", additiveExpression,
                Optional("ESCAPE", additiveExpression));
            booleanPrimary.CanBe(additiveExpression, Optional("NOT"), "IN", inPredicateValue);
            booleanPrimary.CanBe(additiveExpression, "IS", Optional("NOT"), "NULL");
            booleanPrimary.CanBe(additiveExpression, Optional("NOT"), "BETWEEN", additiveExpression, "AND", additiveExpression);
            booleanPrimary.CanBe("EXISTS", "(", queryExpression, ")");
            if (hasGraphExtensions)
            {
                booleanPrimary.CanBe("MATCH", "(", matchGraphPattern, ")");
            }

            inPredicateValue.CanBe("(", Choice(expressionList, queryExpression), ")");

            comparisonOperator
                .CanBe("=")
                .Or("<>")
                .Or("!=")
                .Or("<")
                .Or("<=")
                .Or(">")
                .Or(">=");

            additiveExpression.CanBe(multiplicativeExpression);
            additiveExpression.CanBe(additiveExpression, Choice("+", "-", "&", "|", "^"), multiplicativeExpression);

            multiplicativeExpression.CanBe(unaryExpression);
            multiplicativeExpression.CanBe(multiplicativeExpression, Choice("*", "/", "%"), unaryExpression);

            unaryExpression.CanBe(collateExpression);
            unaryExpression.CanBe(Choice("+", "-", "~"), unaryExpression);

            collateExpression.CanBe(primaryExpression);
            collateExpression.CanBe(collateExpression, "COLLATE", strictIdentifierTerm);

            primaryExpression.CanBe(literal);
            primaryExpression.CanBe(unicodeStringLiteral);
            primaryExpression.CanBe(variableReference);
            if (hasGraphExtensions)
            {
                primaryExpression.CanBe(graphColumnRef);
            }
            primaryExpression.CanBe(qualifiedName);
            primaryExpression.CanBe(functionCall, Optional(overClause));
            primaryExpression.CanBe(functionCall, graphWithinGroupClause);
            primaryExpression.CanBe("CAST", "(", expression, "AS", typeSpec, ")");
            primaryExpression.CanBe("(", Choice(expression, queryExpression), ")");
            primaryExpression.CanBe(caseExpression);
            primaryExpression.CanBe("LANGUAGE", primaryExpression);

            functionCall.CanBe(qualifiedName, "(", Optional("*"), ")");
            functionCall.CanBe(qualifiedName, "(", Optional("DISTINCT"), functionArgumentList, ")");
            functionCall.CanBe(qualifiedName, "(", "ALL", functionArgumentList, ")");
            functionCall.CanBe(qualifiedName, "(", functionArgumentList, ",", "*", ",", functionArgumentList, ")");
            functionCall.CanBe(qualifiedName, ".", contextualIdentifierTerm, "(", Optional(functionArgumentList), ")");
            functionCall.CanBe(variableReference, ".", contextualIdentifierTerm, "(", Optional(functionArgumentList), ")");
            functionCall.CanBe(Choice("LEFT", "RIGHT", "COALESCE", "NULLIF"), "(", functionArgumentList, ")");
            functionCall.CanBe("IIF", "(", iifArgumentList, ")");
            functionCall.CanBe("UPDATE", "(", functionArgumentList, ")");
            functionCall.CanBe("NEXT", contextualIdentifierTerm, "FOR", qualifiedName);
            functionCall.CanBe("OPENROWSET", "(", openRowsetBulk, ")");
            openRowsetBulk.CanBe("BULK", expression, ",", openRowsetBulkOptionList);
            openRowsetBulkOptionList.Repeat(SeparatedBy(",", openRowsetBulkOption));
            openRowsetBulkOption.OneOf("SINGLE_BLOB", "SINGLE_CLOB", "SINGLE_NCLOB");
            openRowsetBulkOption.CanBe(
                Choice(
                    "DATA_SOURCE", "CODEPAGE", "DATAFILETYPE", "FORMAT", "FORMATFILE", "FORMATFILE_DATA_SOURCE",
                    "FIELDTERMINATOR", "FIELDQUOTE", "ROWTERMINATOR", "FIRSTROW", "LASTROW", "MAXERRORS",
                    "ERRORFILE", "ERRORFILE_DATA_SOURCE", "ROWS_PER_BATCH"),
                "=", namedOptionValue);
            openRowsetBulkOption.CanBe("ORDER", "(", createTableKeyColumnList, ")");
            functionArgumentList.Repeat(SeparatedBy(",", expression));
            iifArgumentList.CanBe(searchCondition, ",", expression, ",", expression);
            if (hasGraphExtensions)
            {
                graphWithinGroupClause.CanBe("WITHIN", "GROUP", "(", "GRAPH", "PATH", ")");
            }
            graphWithinGroupClause.CanBe("WITHIN", "GROUP", "(", "ORDER", "BY", orderItemList, ")");

            overClause.CanBe("OVER", "(", overSpec, ")");
            overPartitionClause.CanBe("PARTITION", "BY", expressionList);
            overFrameExtentOpt.OneOf(
                EmptyTerm.Empty,
                Seq("ROWS", frameClause),
                Seq("RANGE", frameClause));
            overOrderClause.CanBe("ORDER", "BY", orderItemList, overFrameExtentOpt);
            overSpec.OneOf(
                EmptyTerm.Empty,
                overPartitionClause,
                overOrderClause,
                Seq(overPartitionClause, overOrderClause));

            frameClause.CanBe(frameBoundary);
            frameClause.CanBe("BETWEEN", frameBoundary, "AND", frameBoundary);

            frameBoundary.CanBe("UNBOUNDED", Choice("PRECEDING", "FOLLOWING"));
            frameBoundary.CanBe("CURRENT", "ROW");
            frameBoundary.CanBe(number, Choice("PRECEDING", "FOLLOWING"));

            literal.CanBe(number);
            literal.CanBe(stringLiteral);
            literal.CanBe("NULL");
            unicodeStringLiteral.CanBe("N", stringLiteral);
            variableReference.CanBe(variable);

            caseExpression.CanBe("CASE", caseWhenList, Optional("ELSE", expression), "END");
            caseExpression.CanBe("CASE", expression, caseWhenList, Optional("ELSE", expression), "END");
            caseWhenList.Repeat(OneOrMore(caseWhen));
            caseWhen.CanBe("WHEN", Choice(searchCondition, expression), "THEN", expression);

            expressionList.Repeat(SeparatedBy(",", expression));
            groupingSetList.Repeat(SeparatedBy(",", groupingSet));
            groupingSet.CanBe("(", expressionList, ")");
            groupingSet.CanBe("(", ")");
            contextualIdentifierList.Repeat(SeparatedBy(",", contextualIdentifierTerm));

            strictIdentifierTerm.OneOf(
                identifier,
                bracketIdentifier,
                quotedIdentifier,
                tempIdentifier,
                sqlcmdVariable);
            contextualIdentifierTerm.OneOf(strictIdentifierTerm);
            contextualIdentifierTerm.OneOf(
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
