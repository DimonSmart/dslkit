using static DSLKIT.GrammarExamples.MsSql.SqlRule;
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

            gb.Rule(SetOptionName).CanBe(KeywordChoice("""
                ANSI_DEFAULTS ANSI_NULL_DFLT_OFF ANSI_NULL_DFLT_ON ANSI_NULLS ANSI_PADDING ANSI_WARNINGS
                ARITHABORT ARITHIGNORE CONCAT_NULL_YIELDS_NULL CURSOR_CLOSE_ON_COMMIT DATEFIRST
                DATEFORMAT DEADLOCK_PRIORITY FMTONLY FORCEPLAN IMPLICIT_TRANSACTIONS LANGUAGE
                LOCK_TIMEOUT NOCOUNT NOEXEC NUMERIC_ROUNDABORT PARSEONLY QUERY_GOVERNOR_COST_LIMIT
                QUOTED_IDENTIFIER REMOTE_PROC_TRANSACTIONS ROWCOUNT SHOWPLAN_ALL SHOWPLAN_TEXT
                SHOWPLAN_XML TEXTSIZE XACT_ABORT
                """));
            gb.Rule(SetStatisticsOption).CanBe("STATISTICS", Choice("IO", "TIME", "XML", "PROFILE"));
            gb.Rule(SetStatement).OneOf(
                ["SET", VariableReference, Choice("=", CompoundAssignOp), Expression],
                ["SET", SetOptionName, Choice("ON", "OFF")], ["SET", SetOptionName, "=", Expression],
                ["SET", SetOptionName, Expression], ["SET", SetStatisticsOption, Choice("ON", "OFF")],
                ["SET", "IDENTITY_INSERT", QualifiedName, Choice("ON", "OFF")],
                ["SET", "TRANSACTION", "ISOLATION", "LEVEL", SetTransactionIsolationLevel]);

            gb.Rule(SetTransactionIsolationLevel).OneOf(
                ["READ", "UNCOMMITTED"], ["READ", "COMMITTED"], ["REPEATABLE", "READ"], ["SNAPSHOT"],
                ["SERIALIZABLE"]);

            gb.Rule(PrintStatement).CanBe("PRINT", Expression);

            gb.Rule(ReturnStatement).OneOf(["RETURN"], ["RETURN", Expression]);

            gb.Rule(TransactionStatement)
                .CanBe("BEGIN", Choice("TRAN", "TRANSACTION"))
                .Or("BEGIN", Choice("TRAN", "TRANSACTION"), StrictIdentifierTerm)
                .Or("SAVE", Choice("TRAN", "TRANSACTION"), StrictIdentifierTerm)
                .Or("COMMIT", Optional(Choice("TRAN", "TRANSACTION")))
                .Or("COMMIT", Choice("TRAN", "TRANSACTION"), StrictIdentifierTerm)
                .Or("ROLLBACK", Optional(Choice("TRAN", "TRANSACTION")))
                .Or("ROLLBACK", Choice("TRAN", "TRANSACTION"), StrictIdentifierTerm);

            gb.Rule(RaiserrorStatement).CanBe(
                "RAISERROR", Parens(RaiserrorArgList), Optional("WITH", RaiserrorWithOptionList));
            gb.Rule(RaiserrorArgList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(RaiserrorWithOptionList).Repeat(SeparatedBy(",", RaiserrorWithOption));
            gb.Rule(RaiserrorWithOption).CanBe(Choice("LOG", "NOWAIT", "SETERROR"));

            gb.Rule(ThrowStatement).OneOf(["THROW"], ["THROW", Expression, ",", Expression, ",", Expression]);
            gb.Rule(LoopControlStatement)
                .CanBe("BREAK")
                .CanBe("CONTINUE");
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
            gb.Rule(TableTypeDefinition).CanBe("TABLE", Parens(CreateTableElementList), Optional(CreateTableOptions));
            gb.Rule(TypeArgument)
                .CanBe(Expression);
            gb.Rule(TypeSpec)
                .CanBe(QualifiedName, Optional(Parens(TypeArgument)))
                .Or(QualifiedName, Parens(TypeArgument, ",", TypeArgument));

            gb.Rule(ProcStatementList).OneOf(
                [Optional(StatementSeparatorList), Statement], [ProcStatementList, ";", Statement],
                [ProcStatementList, ImplicitStatementNoLeadingWith]);

            gb.Rule(TryCatchStatement).OneOf(
                ["BEGIN", "TRY", ProcStatementList, "END", "TRY", "BEGIN", "CATCH", Optional(ProcStatementList), "END", "CATCH"],
                ["BEGIN", "TRY", ProcStatementList, StatementSeparatorList, "END", "TRY", "BEGIN", "CATCH", Optional(ProcStatementList, Optional(StatementSeparatorList)), "END", "CATCH"],
                ["BEGIN", "TRY", ProcStatementList, "END", "TRY", "BEGIN", "CATCH", ProcStatementList, StatementSeparatorList, "END", "CATCH"]);

            gb.Rule(CursorReference).CanBe(StrictIdentifierTerm);
            gb.Rule(DeclareCursorStatement).CanBe(
                "DECLARE", StrictIdentifierTerm, "CURSOR", Optional(CursorOptionList), "FOR", QueryExpression);
            gb.Rule(CursorOptionList).Repeat(OneOrMore(CursorOption));
            gb.Rule(CursorOption).CanBe(KeywordChoice("""
                LOCAL GLOBAL FORWARD_ONLY SCROLL STATIC KEYSET DYNAMIC FAST_FORWARD READ_ONLY
                SCROLL_LOCKS OPTIMISTIC TYPE_WARNING INSENSITIVE
                """));
            gb.Rule(CursorOperationStatement).OneOf(["OPEN", CursorReference], ["CLOSE", CursorReference], ["DEALLOCATE", CursorReference], [FetchStatement]);
            gb.Rule(FetchStatement).CanBe(
                "FETCH", Choice("FROM", Seq(FetchDirection, "FROM"), Seq()), CursorReference,
                Optional("INTO", FetchTargetList));
            gb.Rule(FetchDirection).OneOf(["NEXT"], ["PRIOR"], ["FIRST"], ["LAST"], ["ABSOLUTE", Expression], ["RELATIVE", Expression]);
            gb.Rule(FetchTargetList).Repeat(SeparatedBy(",", VariableReference));

            gb.Rule(WaitforTimeValue).CanBe(Choice(stringLiteral, UnicodeStringLiteral, VariableReference));
            gb.Rule(WaitforStatement).CanBe("WAITFOR", Choice("DELAY", "TIME"), WaitforTimeValue);
        }
    }
}
