using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlProceduralGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var ifBranchStatement = gb.Rule("IfBranchStatement");
            var statement = gb.Rule("Statement");
            var statementListOpt = gb.Rule("StatementListOpt");
            var ifStatement = gb.Rule("IfStatement");
            var beginEndStatement = gb.Rule("BeginEndStatement");
            var whileStatement = gb.Rule("WhileStatement");
            var setOptionName = gb.Rule("SetOptionName");
            var setStatisticsOption = gb.Rule("SetStatisticsOption");
            var setStatement = gb.Rule("SetStatement");
            var setTransactionIsolationLevel = gb.Rule("SetTransactionIsolationLevel");
            var printStatement = gb.Rule("PrintStatement");
            var returnStatement = gb.Rule("ReturnStatement");
            var transactionStatement = gb.Rule("TransactionStatement");
            var raiserrorStatement = gb.Rule("RaiserrorStatement");
            var raiserrorArgList = gb.Rule("RaiserrorArgList");
            var raiserrorWithOptionList = gb.Rule("RaiserrorWithOptionList");
            var raiserrorWithOption = gb.Rule("RaiserrorWithOption");
            var throwStatement = gb.Rule("ThrowStatement");
            var loopControlStatement = gb.Rule("LoopControlStatement");
            var gotoStatement = gb.Rule("GotoStatement");
            var labelOnlyStatement = gb.Rule("LabelOnlyStatement");
            var labelStatement = gb.Rule("LabelStatement");
            var declareStatement = gb.Rule("DeclareStatement");
            var declareItemList = gb.Rule("DeclareItemList");
            var declareItem = gb.Rule("DeclareItem");
            var declareTableVariable = gb.Rule("DeclareTableVariable");
            var tableTypeDefinition = gb.Rule("TableTypeDefinition");
            var createTableElementList = gb.Rule("CreateTableElementList");
            var createTableOptions = gb.Rule("CreateTableOptions");
            var typeArgument = gb.Rule("TypeArgument");
            var procStatementList = gb.Rule("ProcStatementList");
            var statementSeparatorList = gb.Rule("StatementSeparatorList");
            var implicitStatementNoLeadingWith = gb.Rule("ImplicitStatementNoLeadingWith");
            var tryCatchStatement = gb.Rule("TryCatchStatement");
            var cursorReference = gb.Rule("CursorReference");
            var declareCursorStatement = gb.Rule("DeclareCursorStatement");
            var cursorOptionList = gb.Rule("CursorOptionList");
            var cursorOption = gb.Rule("CursorOption");
            var cursorOperationStatement = gb.Rule("CursorOperationStatement");
            var fetchStatement = gb.Rule("FetchStatement");
            var fetchDirection = gb.Rule("FetchDirection");
            var fetchTargetList = gb.Rule("FetchTargetList");
            var waitforTimeValue = gb.Rule("WaitforTimeValue");
            var waitforStatement = gb.Rule("WaitforStatement");
            var expression = gb.Rule("Expression");
            var qualifiedName = gb.Rule("QualifiedName");
            var queryExpression = gb.Rule("QueryExpression");
            var searchCondition = gb.Rule("SearchCondition");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var typeSpec = gb.Rule("TypeSpec");
            var unicodeStringLiteral = gb.Rule("UnicodeStringLiteral");
            var variableReference = gb.Rule("VariableReference");
            var compoundAssignOp = gb.Rule("CompoundAssignOp");
            var stringLiteral = context.StringLiteralTerminal;

            ifBranchStatement.CanBe(statement, Optional(";"));
            ifStatement.CanBe("IF", searchCondition, Optional(ifBranchStatement, "ELSE"), ifBranchStatement);
            beginEndStatement.CanBe("BEGIN", statementListOpt, "END");
            whileStatement.CanBe("WHILE", searchCondition, statement);

            setOptionName.OneOf(
                "ANSI_DEFAULTS",
                "ANSI_NULL_DFLT_OFF",
                "ANSI_NULL_DFLT_ON",
                "ANSI_NULLS",
                "ANSI_PADDING",
                "ANSI_WARNINGS",
                "ARITHABORT",
                "ARITHIGNORE",
                "CONCAT_NULL_YIELDS_NULL",
                "CURSOR_CLOSE_ON_COMMIT",
                "DATEFIRST",
                "DATEFORMAT",
                "DEADLOCK_PRIORITY",
                "FMTONLY",
                "FORCEPLAN",
                "IMPLICIT_TRANSACTIONS",
                "LANGUAGE",
                "LOCK_TIMEOUT",
                "NOCOUNT",
                "NOEXEC",
                "NUMERIC_ROUNDABORT",
                "PARSEONLY",
                "QUERY_GOVERNOR_COST_LIMIT",
                "QUOTED_IDENTIFIER",
                "REMOTE_PROC_TRANSACTIONS",
                "ROWCOUNT",
                "SHOWPLAN_ALL",
                "SHOWPLAN_TEXT",
                "SHOWPLAN_XML",
                "TEXTSIZE",
                "XACT_ABORT");
            setStatisticsOption
                .CanBe("STATISTICS", "IO")
                .Or("STATISTICS", "TIME")
                .Or("STATISTICS", "XML")
                .Or("STATISTICS", "PROFILE");
            setStatement.CanBe("SET", variableReference, Choice("=", compoundAssignOp), expression);
            setStatement.CanBe("SET", setOptionName, Choice("ON", "OFF"));
            setStatement.CanBe("SET", setOptionName, "=", expression);
            setStatement.CanBe("SET", setOptionName, expression);
            setStatement.CanBe("SET", setStatisticsOption, Choice("ON", "OFF"));
            setStatement.CanBe("SET", "IDENTITY_INSERT", qualifiedName, Choice("ON", "OFF"));
            setStatement.CanBe("SET", "TRANSACTION", "ISOLATION", "LEVEL", setTransactionIsolationLevel);

            setTransactionIsolationLevel
                .CanBe("READ", "UNCOMMITTED")
                .Or("READ", "COMMITTED")
                .Or("REPEATABLE", "READ")
                .Or("SNAPSHOT")
                .Or("SERIALIZABLE");

            printStatement.CanBe("PRINT", expression);

            returnStatement
                .CanBe("RETURN")
                .Or("RETURN", expression);

            transactionStatement
                .CanBe("BEGIN", "TRAN")
                .Or("BEGIN", "TRANSACTION")
                .Or("BEGIN", "TRAN", strictIdentifierTerm)
                .Or("BEGIN", "TRANSACTION", strictIdentifierTerm)
                .Or("SAVE", "TRAN", strictIdentifierTerm)
                .Or("SAVE", "TRANSACTION", strictIdentifierTerm)
                .Or("COMMIT")
                .Or("COMMIT", "TRAN")
                .Or("COMMIT", "TRANSACTION")
                .Or("COMMIT", "TRAN", strictIdentifierTerm)
                .Or("COMMIT", "TRANSACTION", strictIdentifierTerm)
                .Or("ROLLBACK")
                .Or("ROLLBACK", "TRAN")
                .Or("ROLLBACK", "TRANSACTION")
                .Or("ROLLBACK", "TRAN", strictIdentifierTerm)
                .Or("ROLLBACK", "TRANSACTION", strictIdentifierTerm);

            raiserrorStatement.CanBe("RAISERROR", "(", raiserrorArgList, ")", Optional("WITH", raiserrorWithOptionList));
            raiserrorArgList.Repeat(SeparatedBy(",", expression));
            raiserrorWithOptionList.Repeat(SeparatedBy(",", raiserrorWithOption));
            raiserrorWithOption.OneOf("LOG", "NOWAIT", "SETERROR");

            throwStatement
                .CanBe("THROW")
                .Or("THROW", expression, ",", expression, ",", expression);
            loopControlStatement
                .CanBe("BREAK")
                .OneOf("CONTINUE");
            gotoStatement.CanBe("GOTO", strictIdentifierTerm);
            labelOnlyStatement.CanBe(strictIdentifierTerm, ":");
            labelStatement.CanBe(labelOnlyStatement);

            declareStatement.CanBe("DECLARE", Choice(declareItemList, declareTableVariable));
            declareItemList.Repeat(SeparatedBy(",", declareItem));
            declareItem.CanBe(variableReference, typeSpec, Optional("=", expression));
            declareItem.CanBe(variableReference, typeSpec, "NOT", "NULL", Optional("=", expression));
            declareItem.CanBe(variableReference, typeSpec, "NULL", Optional("=", expression));
            declareItem.CanBe(variableReference, "AS", typeSpec, Optional("=", expression));
            declareItem.CanBe(variableReference, "AS", typeSpec, "NOT", "NULL", Optional("=", expression));
            declareTableVariable.CanBe(variableReference, Optional("AS"), tableTypeDefinition);
            tableTypeDefinition.CanBe("TABLE", "(", createTableElementList, ")", Optional(createTableOptions));
            typeArgument
                .CanBe(expression);
            typeSpec.CanBe(qualifiedName, Optional("(", typeArgument, ")"));
            typeSpec.CanBe(qualifiedName, "(", typeArgument, ",", typeArgument, ")");

            procStatementList.CanBe(Optional(statementSeparatorList), statement);
            procStatementList.CanBe(procStatementList, ";", statement);
            procStatementList.CanBe(procStatementList, implicitStatementNoLeadingWith);

            tryCatchStatement.CanBe(
                "BEGIN", "TRY",
                procStatementList,
                "END", "TRY",
                "BEGIN", "CATCH",
                "END", "CATCH");
            tryCatchStatement.CanBe(
                "BEGIN", "TRY",
                procStatementList,
                "END", "TRY",
                "BEGIN", "CATCH",
                procStatementList,
                "END", "CATCH");
            tryCatchStatement.CanBe(
                "BEGIN", "TRY",
                procStatementList, statementSeparatorList,
                "END", "TRY",
                "BEGIN", "CATCH",
                "END", "CATCH");
            tryCatchStatement.CanBe(
                "BEGIN", "TRY",
                procStatementList, statementSeparatorList,
                "END", "TRY",
                "BEGIN", "CATCH",
                procStatementList,
                "END", "CATCH");
            tryCatchStatement.CanBe(
                "BEGIN", "TRY",
                procStatementList, statementSeparatorList,
                "END", "TRY",
                "BEGIN", "CATCH",
                procStatementList, statementSeparatorList,
                "END", "CATCH");
            tryCatchStatement.CanBe(
                "BEGIN", "TRY",
                procStatementList,
                "END", "TRY",
                "BEGIN", "CATCH",
                procStatementList, statementSeparatorList,
                "END", "CATCH");

            cursorReference.CanBe(strictIdentifierTerm);
            declareCursorStatement.OneOf(
                Seq("DECLARE", strictIdentifierTerm, "CURSOR", "FOR", queryExpression),
                Seq("DECLARE", strictIdentifierTerm, "CURSOR", cursorOptionList, "FOR", queryExpression));
            cursorOptionList.Repeat(OneOrMore(cursorOption));
            cursorOption.OneOf(
                "LOCAL",
                "GLOBAL",
                "FORWARD_ONLY",
                "SCROLL",
                "STATIC",
                "KEYSET",
                "DYNAMIC",
                "FAST_FORWARD",
                "READ_ONLY",
                "SCROLL_LOCKS",
                "OPTIMISTIC",
                "TYPE_WARNING",
                "INSENSITIVE");
            cursorOperationStatement.OneOf(
                Seq("OPEN", cursorReference),
                Seq("CLOSE", cursorReference),
                Seq("DEALLOCATE", cursorReference),
                fetchStatement);
            fetchStatement.OneOf(
                Seq("FETCH", "FROM", cursorReference),
                Seq("FETCH", "FROM", cursorReference, "INTO", fetchTargetList),
                Seq("FETCH", fetchDirection, "FROM", cursorReference),
                Seq("FETCH", fetchDirection, "FROM", cursorReference, "INTO", fetchTargetList),
                Seq("FETCH", cursorReference),
                Seq("FETCH", cursorReference, "INTO", fetchTargetList));
            fetchDirection.OneOf(
                "NEXT",
                "PRIOR",
                "FIRST",
                "LAST",
                Seq("ABSOLUTE", expression),
                Seq("RELATIVE", expression));
            fetchTargetList.Repeat(SeparatedBy(",", variableReference));

            waitforTimeValue.OneOf(
                stringLiteral,
                unicodeStringLiteral,
                variableReference);
            waitforStatement.OneOf(
                Seq("WAITFOR", "DELAY", waitforTimeValue),
                Seq("WAITFOR", "TIME", waitforTimeValue));
        }
    }
}
