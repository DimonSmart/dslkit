using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlDmlGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var updateStatement = gb.Rule("UpdateStatement");
            var updateSetList = gb.Rule("UpdateSetList");
            var updateSetItem = gb.Rule("UpdateSetItem");
            var compoundAssignOp = gb.Rule("CompoundAssignOp");
            var insertStatement = gb.Rule("InsertStatement");
            var insertTarget = gb.Rule("InsertTarget");
            var insertColumnList = gb.Rule("InsertColumnList");
            var insertValueList = gb.Rule("InsertValueList");
            var rowValue = gb.Rule("RowValue");
            var rowValueList = gb.Rule("RowValueList");
            var deleteStatement = gb.Rule("DeleteStatement");
            var deleteTopClause = gb.Rule("DeleteTopClause");
            var deleteTarget = gb.Rule("DeleteTarget");
            var deleteTargetSimple = gb.Rule("DeleteTargetSimple");
            var deleteTargetRowset = gb.Rule("DeleteTargetRowset");
            var rowsetFunctionLimited = gb.Rule("RowsetFunctionLimited");
            var tableHintLimitedList = gb.Rule("TableHintLimitedList");
            var tableHintLimited = gb.Rule("TableHintLimited");
            var tableHintLimitedName = gb.Rule("TableHintLimitedName");
            var deleteStatementTail = gb.Rule("DeleteStatementTail");
            var deleteStatementTailNoOutput = gb.Rule("DeleteStatementTailNoOutput");
            var deleteStatementTailNoFrom = gb.Rule("DeleteStatementTailNoFrom");
            var deleteOptionOpt = gb.Rule("DeleteOptionOpt");
            var dmlOutputClause = gb.Rule("DeleteOutputClause");
            var dmlOutputTarget = gb.Rule("DeleteOutputTarget");
            var dmlOutputIntoColumnListOpt = gb.Rule("DeleteOutputIntoColumnListOpt");
            var deleteSourceFromClause = gb.Rule("DeleteSourceFromClause");
            var deleteWhereClause = gb.Rule("DeleteWhereClause");
            var queryOptionClause = gb.Rule("DeleteOptionClause");
            var queryHintList = gb.Rule("DeleteQueryHintList");
            var queryHint = gb.Rule("DeleteQueryHint");
            var optionClause = gb.Rule("OptionClause");
            var executeStatement = gb.Rule("ExecuteStatement");
            var expression = gb.Rule("Expression");
            var expressionList = gb.Rule("ExpressionList");
            var functionCall = gb.Rule("FunctionCall");
            var graphColumnRef = context.GraphColumnRefTerminal;
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var qualifiedName = gb.Rule("QualifiedName");
            var queryExpression = gb.Rule("QueryExpression");
            var searchCondition = gb.Rule("SearchCondition");
            var selectItemList = gb.Rule("SelectItemList");
            var tableFactor = gb.Rule("TableFactor");
            var tableSourceList = gb.Rule("TableSourceList");
            var variableReference = gb.Rule("VariableReference");
            var dmlIdentifierTerm = gb.Rule("DmlIdentifierTerm");
            var dmlIdentifierList = gb.Rule("DmlIdentifierList");
            var dmlObjectIdentifierTerm = gb.Rule("DmlObjectIdentifierTerm");
            var dmlQualifiedName = gb.Rule("DmlQualifiedName");
            var dmlTableHintQualifiedName = gb.Rule("DmlTableHintQualifiedName");

            dmlIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME", "SOURCE", "TARGET");
            dmlObjectIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("POLICY");
            dmlIdentifierList.Repeat(SeparatedBy(",", dmlIdentifierTerm));
            dmlQualifiedName.Repeat(SeparatedBy(".", dmlObjectIdentifierTerm));
            dmlQualifiedName.CanBe(dmlQualifiedName, ".", ".", dmlObjectIdentifierTerm);
            dmlTableHintQualifiedName.Repeat(SeparatedBy(".", tableHintLimitedName));
            dmlTableHintQualifiedName.CanBe(dmlTableHintQualifiedName, ".", ".", tableHintLimitedName);

            updateStatement.CanBe(
                "UPDATE", tableFactor, "SET", updateSetList,
                Optional("FROM", tableSourceList),
                Optional("WHERE", searchCondition));
            updateSetList.Repeat(SeparatedBy(",", updateSetItem));
            updateSetItem.CanBe(qualifiedName, Choice("=", compoundAssignOp), expression);
            updateSetItem.CanBe(variableReference, Choice("=", compoundAssignOp), expression);
            updateSetItem.CanBe(functionCall);

            compoundAssignOp
                .CanBe("+=")
                .Or("-=")
                .Or("*=")
                .Or("/=")
                .Or("%=")
                .Or("&=")
                .Or("|=")
                .Or("^=");

            insertStatement.CanBe("INSERT", insertTarget, "VALUES", rowValueList);
            insertStatement.CanBe("INSERT", insertTarget, Choice(executeStatement, queryExpression));
            insertStatement.CanBe("INSERT", insertTarget, dmlOutputClause, "VALUES", rowValueList);
            insertStatement.CanBe("INSERT", insertTarget, dmlOutputClause, queryExpression);
            insertTarget.CanBe("INTO", dmlQualifiedName);
            insertTarget.CanBe(dmlQualifiedName);
            insertTarget.CanBe("INTO", dmlQualifiedName, "(", insertColumnList, ")");
            insertTarget.CanBe(dmlQualifiedName, "(", insertColumnList, ")");
            insertTarget.CanBe("INTO", variableReference);
            insertTarget.CanBe(variableReference);
            insertTarget.CanBe("INTO", variableReference, "(", insertColumnList, ")");
            insertTarget.CanBe(variableReference, "(", insertColumnList, ")");
            insertTarget.CanBe("INTO", dmlQualifiedName, "WITH", "(", tableHintLimitedList, ")");
            insertTarget.CanBe(dmlQualifiedName, "WITH", "(", tableHintLimitedList, ")");
            insertTarget.CanBe("INTO", dmlQualifiedName, "(", insertColumnList, ")", "WITH", "(", tableHintLimitedList, ")");
            insertTarget.CanBe("INTO", dmlQualifiedName, "WITH", "(", tableHintLimitedList, ")", "(", insertColumnList, ")");
            insertTarget.CanBe(dmlQualifiedName, "WITH", "(", tableHintLimitedList, ")", "(", insertColumnList, ")");
            insertColumnList.Repeat(SeparatedBy(",", dmlIdentifierTerm));
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                insertColumnList.Repeat(SeparatedBy(",", graphColumnRef));
            }

            insertValueList.Repeat(SeparatedBy(",", expression));
            rowValue.CanBe("(", insertValueList, ")");
            rowValueList.Repeat(SeparatedBy(",", rowValue));

            deleteStatement.CanBe("DELETE", Optional("FROM"), deleteTarget, deleteStatementTail);
            deleteStatement.CanBe("DELETE", deleteTopClause, Optional("FROM"), deleteTarget, deleteStatementTail);

            deleteTopClause.CanBe("TOP", "(", expression, ")", Optional("PERCENT"));

            deleteTarget.CanBe(deleteTargetSimple);
            deleteTarget.CanBe(deleteTargetRowset);

            // Ordinary identifiers and POLICY use DmlQualifiedName, including one-part names.
            // Keep NAME/SOURCE/TARGET as distinct DELETE aliases without a second StrictIdentifierTerm path.
            deleteTargetSimple.CanBe("NAME");
            deleteTargetSimple.CanBe("SOURCE");
            deleteTargetSimple.CanBe("TARGET");
            deleteTargetSimple.CanBe(dmlQualifiedName);
            deleteTargetSimple.CanBe(variableReference);
            deleteTargetSimple.CanBe(Choice("NAME", "SOURCE", "TARGET", dmlQualifiedName), "WITH", "(", tableHintLimitedList, ")");

            deleteTargetRowset.CanBe(rowsetFunctionLimited, Optional("WITH", "(", tableHintLimitedList, ")"));
            rowsetFunctionLimited.CanBe(Choice("OPENQUERY", "OPENROWSET"), "(", expressionList, ")");

            tableHintLimitedList.Repeat(SeparatedBy(",", tableHintLimited));
            tableHintLimited
                .CanBe(tableHintLimitedName, "=", expression)
                .Or(tableHintLimitedName, "(", expressionList, ")")
                .Or(dmlTableHintQualifiedName)
                .Or(dmlTableHintQualifiedName, "=", expression)
                .Or(dmlTableHintQualifiedName, "(", expressionList, ")");
            tableHintLimitedName.OneOf(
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

            deleteStatementTail.CanBe(dmlOutputClause, deleteStatementTailNoOutput);
            deleteStatementTail.CanBe(deleteStatementTailNoOutput);
            deleteStatementTailNoOutput.CanBe(deleteSourceFromClause, deleteStatementTailNoFrom);
            deleteStatementTailNoOutput.CanBe(deleteStatementTailNoFrom);
            deleteStatementTailNoFrom.CanBe(deleteWhereClause, deleteOptionOpt);
            deleteStatementTailNoFrom.CanBe(deleteOptionOpt);
            deleteOptionOpt.CanBe(Optional(queryOptionClause));

            dmlOutputClause.CanBe("OUTPUT", selectItemList, Optional("INTO", dmlOutputTarget, dmlOutputIntoColumnListOpt));
            dmlOutputTarget.CanBe(dmlQualifiedName);
            dmlOutputTarget.CanBe(variableReference);
            dmlOutputIntoColumnListOpt.CanBe(Optional("(", dmlIdentifierList, ")"));

            deleteSourceFromClause.CanBe("FROM", tableSourceList);

            deleteWhereClause
                .CanBe("WHERE", searchCondition)
                .Or("WHERE", "CURRENT", "OF", dmlIdentifierTerm)
                .Or("WHERE", "CURRENT", "OF", variableReference)
                .Or("WHERE", "CURRENT", "OF", "GLOBAL", dmlIdentifierTerm)
                .Or("WHERE", "CURRENT", "OF", "GLOBAL", variableReference);

            queryOptionClause.CanBe("OPTION", "(", queryHintList, ")");
            queryHintList.Repeat(SeparatedBy(",", queryHint));
            queryHint.CanBe("MAXDOP", Optional("="), expression);
            queryHint.CanBe("MAXRECURSION", Optional("="), expression);
            queryHint.CanBe("QUERYTRACEON", expression);
            queryHint.CanBe(Choice("MIN_GRANT_PERCENT", "MAX_GRANT_PERCENT", "LABEL"), "=", expression);
            queryHint.CanBe("USE", "HINT", "(", expressionList, ")");
            queryHint.CanBe(Choice("HASH", "MERGE", "LOOP"), "JOIN");
            queryHint.CanBe(Choice("HASH", "ORDER"), "GROUP");
            queryHint.CanBe(Choice("MERGE", "HASH", "CONCAT"), "UNION");
            queryHint.CanBe("FORCE", "ORDER");
            queryHint.CanBe(Choice("KEEP", "KEEPFIXED", "ROBUST"), "PLAN");
            queryHint
                .OneOf("RECOMPILE", "IGNORE_NONCLUSTERED_COLUMNSTORE_INDEX");

            optionClause.CanBe("OPTION", "(", queryHintList, ")");
        }
    }
}
