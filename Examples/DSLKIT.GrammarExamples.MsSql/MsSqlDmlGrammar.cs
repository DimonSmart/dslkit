using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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

            gb.Rule(DmlIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME", "SOURCE", "TARGET");
            gb.Rule(DmlObjectIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("POLICY");
            gb.Rule(DmlIdentifierList).Repeat(SeparatedBy(",", DmlIdentifierTerm));
            gb.Rule(DmlQualifiedName).Repeat(SeparatedBy(".", DmlObjectIdentifierTerm));
            gb.Rule(DmlQualifiedName).CanBe(DmlQualifiedName, ".", ".", DmlObjectIdentifierTerm);
            gb.Rule(DmlTableHintQualifiedName).Repeat(SeparatedBy(".", TableHintLimitedName));
            gb.Rule(DmlTableHintQualifiedName).CanBe(DmlTableHintQualifiedName, ".", ".", TableHintLimitedName);

            gb.Rule(UpdateStatement).CanBe(
                "UPDATE", TableFactor, "SET", UpdateSetList,
                Optional("FROM", TableSourceList),
                Optional("WHERE", SearchCondition));
            gb.Rule(UpdateSetList).Repeat(SeparatedBy(",", UpdateSetItem));
            gb.Rule(UpdateSetItem)
                .CanBe(QualifiedName, Choice("=", CompoundAssignOp), Expression)
                .Or(VariableReference, Choice("=", CompoundAssignOp), Expression)
                .Or(FunctionCall);

            gb.Rule(CompoundAssignOp)
                .CanBe("+=")
                .Or("-=")
                .Or("*=")
                .Or("/=")
                .Or("%=")
                .Or("&=")
                .Or("|=")
                .Or("^=");

            gb.Rule(InsertStatement)
                .CanBe("INSERT", InsertTarget, "VALUES", RowValueList)
                .Or("INSERT", InsertTarget, Choice(ExecuteStatement, QueryExpression))
                .Or("INSERT", InsertTarget, DeleteOutputClause, "VALUES", RowValueList)
                .Or("INSERT", InsertTarget, DeleteOutputClause, QueryExpression);
            gb.Rule(InsertTarget)
                .CanBe("INTO", DmlQualifiedName)
                .Or(DmlQualifiedName)
                .Or("INTO", DmlQualifiedName, "(", InsertColumnList, ")")
                .Or(DmlQualifiedName, "(", InsertColumnList, ")")
                .Or("INTO", VariableReference)
                .Or(VariableReference)
                .Or("INTO", VariableReference, "(", InsertColumnList, ")")
                .Or(VariableReference, "(", InsertColumnList, ")")
                .Or("INTO", DmlQualifiedName, "WITH", "(", TableHintLimitedList, ")")
                .Or(DmlQualifiedName, "WITH", "(", TableHintLimitedList, ")")
                .Or("INTO", DmlQualifiedName, "(", InsertColumnList, ")", "WITH", "(", TableHintLimitedList, ")")
                .Or("INTO", DmlQualifiedName, "WITH", "(", TableHintLimitedList, ")", "(", InsertColumnList, ")")
                .Or(DmlQualifiedName, "WITH", "(", TableHintLimitedList, ")", "(", InsertColumnList, ")");
            gb.Rule(InsertColumnList).Repeat(SeparatedBy(",", DmlIdentifierTerm));
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                gb.Rule(InsertColumnList).Repeat(SeparatedBy(",", graphColumnRef));
            }

            gb.Rule(InsertValueList).Repeat(SeparatedBy(",", Expression));
            gb.Rule(RowValue).CanBe("(", InsertValueList, ")");
            gb.Rule(RowValueList).Repeat(SeparatedBy(",", RowValue));

            gb.Rule(DeleteStatement)
                .CanBe("DELETE", Optional("FROM"), DeleteTarget, DeleteStatementTail)
                .Or("DELETE", DeleteTopClause, Optional("FROM"), DeleteTarget, DeleteStatementTail);

            gb.Rule(DeleteTopClause).CanBe("TOP", "(", Expression, ")", Optional("PERCENT"));

            gb.Rule(DeleteTarget)
                .CanBe(DeleteTargetSimple)
                .Or(DeleteTargetRowset);

            // Ordinary identifiers and POLICY use DmlQualifiedName, including one-part names.
            // Keep NAME/SOURCE/TARGET as distinct DELETE aliases without a second StrictIdentifierTerm path.
            gb.Rule(DeleteTargetSimple)
                .CanBe("NAME")
                .Or("SOURCE")
                .Or("TARGET")
                .Or(DmlQualifiedName)
                .Or(VariableReference)
                .Or(Choice("NAME", "SOURCE", "TARGET", DmlQualifiedName), "WITH", "(", TableHintLimitedList, ")");

            gb.Rule(DeleteTargetRowset).CanBe(RowsetFunctionLimited, Optional("WITH", "(", TableHintLimitedList, ")"));
            gb.Rule(RowsetFunctionLimited).CanBe(Choice("OPENQUERY", "OPENROWSET"), "(", ExpressionList, ")");

            gb.Rule(TableHintLimitedList).Repeat(SeparatedBy(",", TableHintLimited));
            gb.Rule(TableHintLimited)
                .CanBe(TableHintLimitedName, "=", Expression)
                .Or(TableHintLimitedName, "(", ExpressionList, ")")
                .Or(DmlTableHintQualifiedName)
                .Or(DmlTableHintQualifiedName, "=", Expression)
                .Or(DmlTableHintQualifiedName, "(", ExpressionList, ")");
            gb.Rule(TableHintLimitedName).OneOf(
                "HOLDLOCK",
                "NOLOCK",
                "READUNCOMMITTED",
                "UPDLOCK",
                "REPEATABLEREAD",
                "SERIALIZABLE",
                "READCOMMITTED",
                "READCOMMITTEDLOCK",
                "TABLOCK",
                "TABLOCKX",
                "PAGLOCK",
                "ROWLOCK",
                "NOWAIT",
                "READPAST",
                "XLOCK",
                "SNAPSHOT",
                "NOEXPAND",
                "INDEX",
                "FORCESEEK",
                "FORCESCAN");

            gb.Rule(DeleteStatementTail)
                .CanBe(DeleteOutputClause, DeleteStatementTailNoOutput)
                .Or(DeleteStatementTailNoOutput);
            gb.Rule(DeleteStatementTailNoOutput)
                .CanBe(DeleteSourceFromClause, DeleteStatementTailNoFrom)
                .Or(DeleteStatementTailNoFrom);
            gb.Rule(DeleteStatementTailNoFrom)
                .CanBe(DeleteWhereClause, DeleteOptionOpt)
                .Or(DeleteOptionOpt);
            gb.Rule(DeleteOptionOpt).CanBe(Optional(DeleteOptionClause));

            gb.Rule(DeleteOutputClause).CanBe("OUTPUT", SelectItemList, Optional("INTO", DeleteOutputTarget, DeleteOutputIntoColumnListOpt));
            gb.Rule(DeleteOutputTarget)
                .CanBe(DmlQualifiedName)
                .Or(VariableReference);
            gb.Rule(DeleteOutputIntoColumnListOpt).CanBe(Optional("(", DmlIdentifierList, ")"));

            gb.Rule(DeleteSourceFromClause).CanBe("FROM", TableSourceList);

            gb.Rule(DeleteWhereClause)
                .CanBe("WHERE", SearchCondition)
                .Or("WHERE", "CURRENT", "OF", DmlIdentifierTerm)
                .Or("WHERE", "CURRENT", "OF", VariableReference)
                .Or("WHERE", "CURRENT", "OF", "GLOBAL", DmlIdentifierTerm)
                .Or("WHERE", "CURRENT", "OF", "GLOBAL", VariableReference);

            gb.Rule(DeleteOptionClause).CanBe("OPTION", "(", DeleteQueryHintList, ")");
            gb.Rule(DeleteQueryHintList).Repeat(SeparatedBy(",", DeleteQueryHint));
            gb.Rule(DeleteQueryHint)
                .CanBe("MAXDOP", Optional("="), Expression)
                .Or("MAXRECURSION", Optional("="), Expression)
                .Or("QUERYTRACEON", Expression)
                .Or(Choice("MIN_GRANT_PERCENT", "MAX_GRANT_PERCENT", "LABEL"), "=", Expression)
                .Or("USE", "HINT", "(", ExpressionList, ")")
                .Or(Choice("HASH", "MERGE", "LOOP"), "JOIN")
                .Or(Choice("HASH", "ORDER"), "GROUP")
                .Or(Choice("MERGE", "HASH", "CONCAT"), "UNION")
                .Or("FORCE", "ORDER")
                .Or(Choice("KEEP", "KEEPFIXED", "ROBUST"), "PLAN");
            gb.Rule(DeleteQueryHint)
                .OneOf("RECOMPILE", "IGNORE_NONCLUSTERED_COLUMNSTORE_INDEX");

            gb.Rule(OptionClause).CanBe("OPTION", "(", DeleteQueryHintList, ")");
        }
    }
}
