using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlDmlGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var graphColumnRef = context.GraphColumnRefTerminal;

            gb.Rule(DmlIdentifierTerm).CanBe(Choice(StrictIdentifierTerm, "NAME", "SOURCE", "TARGET"));
            gb.Rule(DmlObjectIdentifierTerm).CanBe(Choice(StrictIdentifierTerm, "POLICY"));
            gb.Rule(DmlIdentifierList).Repeat(SeparatedBy(",", DmlIdentifierTerm));
            gb.Rule(DmlQualifiedName).Repeat(SeparatedBy(".", DmlObjectIdentifierTerm));
            gb.Rule(DmlQualifiedName).CanBe(DmlQualifiedName, ".", ".", DmlObjectIdentifierTerm);
            gb.Rule(DmlTableHintQualifiedName).Repeat(SeparatedBy(".", TableHintLimitedName));
            gb.Rule(DmlTableHintQualifiedName).CanBe(DmlTableHintQualifiedName, ".", ".", TableHintLimitedName);

            gb.Rule(UpdateStatement).CanBe(
                "UPDATE", TableFactor, "SET", UpdateSetList,
                Optional(DeleteOutputClause),
                Optional("FROM", TableSourceList),
                Optional("WHERE", SearchCondition));
            gb.Rule(UpdateSetList).Repeat(SeparatedBy(",", UpdateSetItem));
            gb.Rule(UpdateSetItem).OneOf(
                [Choice(QualifiedName, VariableReference), Choice("=", CompoundAssignOp), Expression], [FunctionCall]);

            gb.Rule(CompoundAssignOp).CanBe(Choice("+=", "-=", "*=", "/=", "%=", "&=", "|=", "^="));

            gb.Rule(InsertStatement)
                .CanBe("INSERT", InsertTarget, "VALUES", RowValueList)
                .Or("INSERT", InsertTarget, Choice(ExecuteStatement, QueryExpression))
                .Or("INSERT", InsertTarget, DeleteOutputClause, "VALUES", RowValueList)
                .Or("INSERT", InsertTarget, DeleteOutputClause, QueryExpression)
                .Or("INSERT", InsertTarget, Optional(DeleteOutputClause), "DEFAULT", "VALUES");
            var optionalInto = Choice("INTO", Seq());
            gb.Rule(InsertTarget).OneOf(
                [optionalInto, DmlQualifiedName],
                [optionalInto, DmlQualifiedName, Parens(InsertColumnList)],
                [optionalInto, VariableReference],
                [optionalInto, VariableReference, Parens(InsertColumnList)],
                [optionalInto, DmlQualifiedName, "WITH", Parens(TableHintLimitedList)],
                ["INTO", DmlQualifiedName, Parens(InsertColumnList), "WITH", Parens(TableHintLimitedList)],
                [optionalInto, DmlQualifiedName, "WITH", Parens(TableHintLimitedList), Parens(InsertColumnList)]);
            gb.Rule(InsertColumnList).Repeat(SeparatedBy(",", DmlIdentifierTerm));
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                gb.Rule(InsertColumnList).Repeat(SeparatedBy(",", graphColumnRef));
            }

            gb.Rule(InsertValueList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(RowValue).CanBe(Parens(InsertValueList));
            gb.Rule(RowValueList).Repeat(SeparatedBy(",", RowValue));

            gb.Rule(DeleteStatement).CanBe(
                "DELETE", Optional(DeleteTopClause), Optional("FROM"), DeleteTarget, DeleteStatementTail);

            gb.Rule(DeleteTopClause).CanBe("TOP", Parens(Expression), Optional("PERCENT"));

            gb.Rule(DeleteTarget).CanBe(Choice(DeleteTargetSimple, DeleteTargetRowset));

            // Ordinary identifiers and POLICY use DmlQualifiedName, including one-part names.
            // Keep NAME/SOURCE/TARGET as distinct DELETE aliases without a second StrictIdentifierTerm path.
            gb.Rule(DeleteTargetSimple).OneOf(
                ["NAME"], ["SOURCE"], ["TARGET"], [DmlQualifiedName], [VariableReference],
                [Choice("NAME", "SOURCE", "TARGET", DmlQualifiedName), "WITH", Parens(TableHintLimitedList)]);

            gb.Rule(DeleteTargetRowset).CanBe(RowsetFunctionLimited, Optional("WITH", Parens(TableHintLimitedList)));
            gb.Rule(RowsetFunctionLimited).OneOf(
                ["OPENQUERY", Parens(StrictIdentifierTerm, ",", Choice(context.StringLiteralTerminal, UnicodeStringLiteral))],
                ["OPENROWSET", Parens(ExpressionList)]);

            gb.Rule(TableHintLimitedList).Repeat(SeparatedBy(",", TableHintLimited));
            gb.Rule(TableHintLimited).OneOf(
                [TableHintLimitedName, "=", Expression], [TableHintLimitedName, Parens(ExpressionList)],
                [DmlTableHintQualifiedName], [DmlTableHintQualifiedName, "=", Expression],
                [DmlTableHintQualifiedName, Parens(ExpressionList)]);
            gb.Rule(TableHintLimitedName).CanBe(KeywordChoice("""
                HOLDLOCK NOLOCK READUNCOMMITTED UPDLOCK REPEATABLEREAD SERIALIZABLE READCOMMITTED
                READCOMMITTEDLOCK TABLOCK TABLOCKX PAGLOCK ROWLOCK NOWAIT READPAST XLOCK SNAPSHOT
                NOEXPAND INDEX FORCESEEK FORCESCAN
                """));

            gb.Rule(DeleteStatementTail).CanBe(Choice(DeleteOutputClause, Seq()), DeleteStatementTailNoOutput);
            gb.Rule(DeleteStatementTailNoOutput).CanBe(Choice(DeleteSourceFromClause, Seq()), DeleteStatementTailNoFrom);
            gb.Rule(DeleteStatementTailNoFrom).CanBe(Choice(DeleteWhereClause, Seq()), DeleteOptionOpt);
            gb.Rule(DeleteOptionOpt).CanBe(Optional(DeleteOptionClause));

            gb.Rule(DeleteOutputClause).CanBe("OUTPUT", SelectItemList, Optional("INTO", DeleteOutputTarget, DeleteOutputIntoColumnListOpt));
            gb.Rule(DeleteOutputTarget).CanBe(Choice(DmlQualifiedName, VariableReference));
            gb.Rule(DeleteOutputIntoColumnListOpt).CanBe(Optional(Parens(DmlIdentifierList)));

            gb.Rule(DeleteSourceFromClause).CanBe("FROM", TableSourceList);

            gb.Rule(DeleteWhereClause)
                .CanBe("WHERE", SearchCondition)
                .Or("WHERE", "CURRENT", "OF", Optional("GLOBAL"), Choice(DmlIdentifierTerm, VariableReference));

            gb.Rule(DeleteOptionClause).CanBe("OPTION", Parens(DeleteQueryHintList));
            gb.Rule(DeleteQueryHintList).Repeat(SeparatedBy(",", DeleteQueryHint));
            gb.Rule(DeleteQueryHint).OneOf(
                [Choice("MAXDOP", "MAXRECURSION"), Optional("="), Expression],
                ["QUERYTRACEON", Expression],
                [Choice("MIN_GRANT_PERCENT", "MAX_GRANT_PERCENT", "LABEL"), "=", Expression],
                ["USE", "HINT", Parens(ExpressionList)], [Choice("HASH", "MERGE", "LOOP"), "JOIN"],
                [Choice("HASH", "ORDER"), "GROUP"], [Choice("MERGE", "HASH", "CONCAT"), "UNION"],
                ["FORCE", "ORDER"], [Choice("KEEP", "KEEPFIXED", "ROBUST"), "PLAN"]);
            gb.Rule(DeleteQueryHint)
                .CanBe(Choice("RECOMPILE", "IGNORE_NONCLUSTERED_COLUMNSTORE_INDEX"));

            gb.Rule(OptionClause).CanBe("OPTION", Parens(DeleteQueryHintList));
        }
    }
}
