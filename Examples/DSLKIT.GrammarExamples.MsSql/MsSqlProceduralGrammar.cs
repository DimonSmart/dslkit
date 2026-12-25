using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlProceduralGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(IfBranchStatement).CanBe(Statement, Optional(";"));
            gb.Rule(IfStatement).CanBe("IF", SearchCondition, Optional(IfBranchStatement, "ELSE"), IfBranchStatement);
            gb.Rule(BeginEndStatement).CanBe("BEGIN", StatementListOpt, "END");
            gb.Rule(WhileStatement).CanBe("WHILE", SearchCondition, Statement);

            gb.Rule(SetOptionName).OneOf(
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
            gb.Rule(SetStatisticsOption)
                .CanBe("STATISTICS", "IO")
                .Or("STATISTICS", "TIME")
                .Or("STATISTICS", "XML")
                .Or("STATISTICS", "PROFILE");
            gb.Rule(SetStatement)
                .CanBe("SET", VariableReference, Choice("=", CompoundAssignOp), Expression)
                .Or("SET", SetOptionName, Choice("ON", "OFF"))
                .Or("SET", SetOptionName, "=", Expression)
                .Or("SET", SetOptionName, Expression)
                .Or("SET", SetStatisticsOption, Choice("ON", "OFF"))
                .Or("SET", "IDENTITY_INSERT", QualifiedName, Choice("ON", "OFF"))
                .Or("SET", "TRANSACTION", "ISOLATION", "LEVEL", SetTransactionIsolationLevel);

            gb.Rule(SetTransactionIsolationLevel)
                .CanBe("READ", "UNCOMMITTED")
                .Or("READ", "COMMITTED")
                .Or("REPEATABLE", "READ")
                .Or("SNAPSHOT")
                .Or("SERIALIZABLE");

            gb.Rule(PrintStatement).CanBe("PRINT", Expression);

            gb.Rule(ReturnStatement)
                .CanBe("RETURN")
                .Or("RETURN", Expression);

            gb.Rule(TransactionStatement)
                .CanBe("BEGIN", "TRAN")
                .Or("BEGIN", "TRANSACTION")
                .Or("BEGIN", "TRAN", StrictIdentifierTerm)
                .Or("BEGIN", "TRANSACTION", StrictIdentifierTerm)
                .Or("SAVE", "TRAN", StrictIdentifierTerm)
                .Or("SAVE", "TRANSACTION", StrictIdentifierTerm)
                .Or("COMMIT")
                .Or("COMMIT", "TRAN")
                .Or("COMMIT", "TRANSACTION")
                .Or("COMMIT", "TRAN", StrictIdentifierTerm)
                .Or("COMMIT", "TRANSACTION", StrictIdentifierTerm)
                .Or("ROLLBACK")
                .Or("ROLLBACK", "TRAN")
                .Or("ROLLBACK", "TRANSACTION")
                .Or("ROLLBACK", "TRAN", StrictIdentifierTerm)
                .Or("ROLLBACK", "TRANSACTION", StrictIdentifierTerm);

            gb.Rule(RaiserrorStatement).CanBe("RAISERROR", "(", RaiserrorArgList, ")", Optional("WITH", RaiserrorWithOptionList));
            gb.Rule(RaiserrorArgList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(RaiserrorWithOptionList).Repeat(SeparatedBy(",", RaiserrorWithOption));
            gb.Rule(RaiserrorWithOption).OneOf("LOG", "NOWAIT", "SETERROR");

            gb.Rule(ThrowStatement)
                .CanBe("THROW")
                .Or("THROW", Expression, ",", Expression, ",", Expression);
            gb.Rule(LoopControlStatement)
                .CanBe("BREAK")
                .OneOf("CONTINUE");
            gb.Rule(GotoStatement).CanBe("GOTO", StrictIdentifierTerm);
            gb.Rule(LabelOnlyStatement).CanBe(StrictIdentifierTerm, ":");
            gb.Rule(LabelStatement).CanBe(LabelOnlyStatement);

            gb.Rule(DeclareStatement).CanBe("DECLARE", Choice(DeclareItemList, DeclareTableVariable));
            gb.Rule(DeclareItemList).Repeat(SeparatedBy(",", DeclareItem));
            gb.Rule(DeclareItem)
                .CanBe(VariableReference, TypeSpec, Optional("=", Expression))
                .Or(VariableReference, TypeSpec, "NOT", "NULL", Optional("=", Expression))
                .Or(VariableReference, TypeSpec, "NULL", Optional("=", Expression))
                .Or(VariableReference, "AS", TypeSpec, Optional("=", Expression))
                .Or(VariableReference, "AS", TypeSpec, "NOT", "NULL", Optional("=", Expression));
            gb.Rule(DeclareTableVariable).CanBe(VariableReference, Optional("AS"), TableTypeDefinition);
            gb.Rule(TableTypeDefinition).CanBe("TABLE", "(", CreateTableElementList, ")", Optional(CreateTableOptions));
            gb.Rule(TypeArgument)
                .CanBe(Expression);
            gb.Rule(TypeSpec)
                .CanBe(QualifiedName, Optional("(", TypeArgument, ")"))
                .Or(QualifiedName, "(", TypeArgument, ",", TypeArgument, ")");

            gb.Rule(ProcStatementList)
                .CanBe(Optional(StatementSeparatorList), Statement)
                .Or(ProcStatementList, ";", Statement)
                .Or(ProcStatementList, ImplicitStatementNoLeadingWith);

            gb.Rule(TryCatchStatement)
                .CanBe(
                    "BEGIN", "TRY",
                    ProcStatementList,
                    "END", "TRY",
                    "BEGIN", "CATCH",
                    "END", "CATCH")
                .Or(
                    "BEGIN", "TRY",
                    ProcStatementList,
                    "END", "TRY",
                    "BEGIN", "CATCH",
                    ProcStatementList,
                    "END", "CATCH")
                .Or(
                    "BEGIN", "TRY",
                    ProcStatementList, StatementSeparatorList,
                    "END", "TRY",
                    "BEGIN", "CATCH",
                    "END", "CATCH")
                .Or(
                    "BEGIN", "TRY",
                    ProcStatementList, StatementSeparatorList,
                    "END", "TRY",
                    "BEGIN", "CATCH",
                    ProcStatementList,
                    "END", "CATCH")
                .Or(
                    "BEGIN", "TRY",
                    ProcStatementList, StatementSeparatorList,
                    "END", "TRY",
                    "BEGIN", "CATCH",
                    ProcStatementList, StatementSeparatorList,
                    "END", "CATCH")
                .Or(
                    "BEGIN", "TRY",
                    ProcStatementList,
                    "END", "TRY",
                    "BEGIN", "CATCH",
                    ProcStatementList, StatementSeparatorList,
                    "END", "CATCH");

            gb.Rule(CursorReference).CanBe(StrictIdentifierTerm);
            gb.Rule(DeclareCursorStatement).OneOf(
                Seq("DECLARE", StrictIdentifierTerm, "CURSOR", "FOR", QueryExpression),
                Seq("DECLARE", StrictIdentifierTerm, "CURSOR", CursorOptionList, "FOR", QueryExpression));
            gb.Rule(CursorOptionList).Repeat(OneOrMore(CursorOption));
            gb.Rule(CursorOption).OneOf(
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
            gb.Rule(CursorOperationStatement).OneOf(
                Seq("OPEN", CursorReference),
                Seq("CLOSE", CursorReference),
                Seq("DEALLOCATE", CursorReference),
                FetchStatement);
            gb.Rule(FetchStatement).OneOf(
                Seq("FETCH", "FROM", CursorReference),
                Seq("FETCH", "FROM", CursorReference, "INTO", FetchTargetList),
                Seq("FETCH", FetchDirection, "FROM", CursorReference),
                Seq("FETCH", FetchDirection, "FROM", CursorReference, "INTO", FetchTargetList),
                Seq("FETCH", CursorReference),
                Seq("FETCH", CursorReference, "INTO", FetchTargetList));
            gb.Rule(FetchDirection).OneOf(
                "NEXT",
                "PRIOR",
                "FIRST",
                "LAST",
                Seq("ABSOLUTE", Expression),
                Seq("RELATIVE", Expression));
            gb.Rule(FetchTargetList).Repeat(SeparatedBy(",", VariableReference));

            gb.Rule(WaitforTimeValue).OneOf(
                stringLiteral,
                UnicodeStringLiteral,
                VariableReference);
            gb.Rule(WaitforStatement).OneOf(
                Seq("WAITFOR", "DELAY", WaitforTimeValue),
                Seq("WAITFOR", "TIME", WaitforTimeValue));
        }
    }
}
