using static DSLKIT.Terminals.GrammarPatterns;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlProgrammableObjectsGrammar
    {
        public static void Build(
            MsSqlGrammarContext context,
            ITerminal withCheckOptionStart,
            object[] createFunctionPreludeStatementNoLeadingWithAlternatives,
            object[] createFunctionImplicitPreludeStatementNoLeadingWithAlternatives)
        {
            var gb = context.Gb;
            var createProcKeyword = gb.Rule("CreateProcKeyword");
            var createProcHead = gb.Rule("CreateProcHead");
            var createProcName = gb.Rule("CreateProcName");
            var createProcSignature = gb.Rule("CreateProcSignature");
            var createProcSignatureParameterListOpt = gb.Rule("CreateProcSignatureParameterListOpt");
            var createProcSignatureWithClauseOpt = gb.Rule("CreateProcSignatureWithClauseOpt");
            var createProcSignatureForReplicationOpt = gb.Rule("CreateProcSignatureForReplicationOpt");
            var createProcParameterList = gb.Rule("CreateProcParameterList");
            var createProcParameter = gb.Rule("CreateProcParameter");
            var createProcParameterOptionList = gb.Rule("CreateProcParameterOptionList");
            var createProcParameterOption = gb.Rule("CreateProcParameterOption");
            var createProcWithClause = gb.Rule("CreateProcWithClause");
            var createProcOptionList = gb.Rule("CreateProcOptionList");
            var createProcOption = gb.Rule("CreateProcOption");
            var createProcExecuteAsClause = gb.Rule("CreateProcExecuteAsClause");
            var createProcForReplicationClause = gb.Rule("CreateProcForReplicationClause");
            var createProcBody = gb.Rule("CreateProcBody");
            var createProcBodyBlock = gb.Rule("CreateProcBodyBlock");
            var createProcNativeWithClause = gb.Rule("CreateProcNativeWithClause");
            var createProcNativeAtomicOptionList = gb.Rule("CreateProcNativeAtomicOptionList");
            var createProcNativeAtomicOption = gb.Rule("CreateProcNativeAtomicOption");
            var setTransactionIsolationLevel = gb.Rule("SetTransactionIsolationLevel");
            var createProcExternalName = gb.Rule("CreateProcExternalName");
            var createProcStatement = gb.Rule("CreateProcStatement");
            var createFunctionHead = gb.Rule("CreateFunctionHead");
            var createFunctionName = gb.Rule("CreateFunctionName");
            var createFunctionSignature = gb.Rule("CreateFunctionSignature");
            var createFunctionSignatureParameterListOpt = gb.Rule("CreateFunctionSignatureParameterListOpt");
            var createFunctionParameterList = gb.Rule("CreateFunctionParameterList");
            var createFunctionParameter = gb.Rule("CreateFunctionParameter");
            var createFunctionParameterOptionList = gb.Rule("CreateFunctionParameterOptionList");
            var createFunctionParameterOption = gb.Rule("CreateFunctionParameterOption");
            var createFunctionScalarReturnsClause = gb.Rule("CreateFunctionScalarReturnsClause");
            var createFunctionInlineTableReturnsClause = gb.Rule("CreateFunctionInlineTableReturnsClause");
            var createFunctionTableVariableReturnsClause = gb.Rule("CreateFunctionTableVariableReturnsClause");
            var createFunctionTableReturnDefinition = gb.Rule("CreateFunctionTableReturnDefinition");
            var createFunctionTableReturnItemList = gb.Rule("CreateFunctionTableReturnItemList");
            var createFunctionTableReturnItem = gb.Rule("CreateFunctionTableReturnItem");
            var createFunctionWithClause = gb.Rule("CreateFunctionWithClause");
            var createFunctionOptionList = gb.Rule("CreateFunctionOptionList");
            var createFunctionOption = gb.Rule("CreateFunctionOption");
            var createFunctionPreludeStatement = gb.Rule("CreateFunctionPreludeStatement");
            var createFunctionPreludeStatementNoLeadingWith = gb.Rule("CreateFunctionPreludeStatementNoLeadingWith");
            var createFunctionImplicitPreludeStatementNoLeadingWith = gb.Rule("CreateFunctionImplicitPreludeStatementNoLeadingWith");
            var createFunctionPreludeStatementList = gb.Rule("CreateFunctionPreludeStatementList");
            var createFunctionPreludeBeforeReturnOpt = gb.Rule("CreateFunctionPreludeBeforeReturnOpt");
            var createFunctionBodyTrailingSeparatorsOpt = gb.Rule("CreateFunctionBodyTrailingSeparatorsOpt");
            var createFunctionScalarReturnStatement = gb.Rule("CreateFunctionScalarReturnStatement");
            var createFunctionTableVariableReturnStatement = gb.Rule("CreateFunctionTableVariableReturnStatement");
            var createFunctionScalarBody = gb.Rule("CreateFunctionScalarBody");
            var createFunctionInlineTableBody = gb.Rule("CreateFunctionInlineTableBody");
            var createFunctionTableVariableBody = gb.Rule("CreateFunctionTableVariableBody");
            var createFunctionStatement = gb.Rule("CreateFunctionStatement");
            var createViewHead = gb.Rule("CreateViewHead");
            var createViewColumnList = gb.Rule("CreateViewColumnList");
            var createViewOptionClause = gb.Rule("CreateViewOptionClause");
            var createViewQuery = gb.Rule("CreateViewQuery");
            var createViewBody = gb.Rule("CreateViewBody");
            var createViewCheckOptionOpt = gb.Rule("CreateViewCheckOptionOpt");
            var createViewOptionList = gb.Rule("CreateViewOptionList");
            var createViewOption = gb.Rule("CreateViewOption");
            var createViewStatement = gb.Rule("CreateViewStatement");
            var createTableColumnDefinition = gb.Rule("CreateTableColumnDefinition");
            var createTableComputedColumn = gb.Rule("CreateTableComputedColumn");
            var createTableConstraint = gb.Rule("CreateTableConstraint");
            var createTableTableIndex = gb.Rule("CreateTableTableIndex");
            var leadingWithStatement = gb.Rule("LeadingWithStatement");
            var statementList = gb.Rule("StatementList");
            var statementSeparatorList = gb.Rule("StatementSeparatorList");
            var withClause = gb.Rule("WithClause");
            var expression = gb.Rule("Expression");
            var qualifiedName = gb.Rule("QualifiedName");
            var queryExpression = gb.Rule("QueryExpression");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var typeSpec = gb.Rule("TypeSpec");
            var unicodeStringLiteral = gb.Rule("UnicodeStringLiteral");
            var variableReference = gb.Rule("VariableReference");
            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;
            var procExecuteAsIdentifierTerm = gb.Rule("ProcExecuteAsIdentifierTerm");
            var nativeAtomicOnOffValue = gb.Rule("NativeAtomicOnOffValue");
            var viewColumnIdentifierList = gb.Rule("ViewColumnIdentifierList");
            var viewColumnDefinition = gb.Rule("ViewColumnDefinition");
            var viewColumnDefinitionList = gb.Rule("ViewColumnDefinitionList");
            var viewColumnComment = gb.Rule("ViewColumnComment");
            var viewColumnCommentOpt = gb.Rule("ViewColumnCommentOpt");

            createProcKeyword.OneOf("PROC", "PROCEDURE");

            createProcHead.CanBe("CREATE", Optional("OR", "ALTER"), createProcKeyword);
            createProcHead.CanBe("ALTER", createProcKeyword);

            createProcName.CanBe(qualifiedName, Optional(";", number));

            createProcSignatureParameterListOpt.CanBe(Optional(createProcParameterList));
            createProcSignatureWithClauseOpt.CanBe(Optional(createProcWithClause));
            createProcSignatureForReplicationOpt.CanBe(Optional(createProcForReplicationClause));
            createProcSignature.OneOf(
                Seq(createProcName, createProcSignatureParameterListOpt, createProcSignatureWithClauseOpt, createProcSignatureForReplicationOpt));

            createProcParameterList.Repeat(SeparatedBy(",", createProcParameter));
            createProcParameter.CanBe(variableReference, typeSpec, Optional(createProcParameterOptionList));
            createProcParameter.CanBe(variableReference, "AS", typeSpec, Optional(createProcParameterOptionList));
            createProcParameterOptionList.Repeat(OneOrMore(createProcParameterOption));
            createProcParameterOption
                .CanBe("VARYING")
                .Or("NULL")
                .Or("NOT", "NULL")
                .Or("=", expression)
                .Or("OUT")
                .Or("OUTPUT")
                .Or("READONLY");

            createProcWithClause.CanBe("WITH", createProcOptionList);
            createProcOptionList.Repeat(SeparatedBy(",", createProcOption));
            createProcOption
                .CanBe(createProcExecuteAsClause)
                .OneOf("ENCRYPTION", "RECOMPILE", "NATIVE_COMPILATION", "SCHEMABINDING");

            procExecuteAsIdentifierTerm.OneOf(strictIdentifierTerm);
            createProcExecuteAsClause
                .CanBe("EXECUTE", "AS", "CALLER")
                .Or("EXECUTE", "AS", "SELF")
                .Or("EXECUTE", "AS", "OWNER")
                .Or("EXECUTE", "AS", stringLiteral)
                .Or("EXECUTE", "AS", unicodeStringLiteral)
                .Or("EXECUTE", "AS", procExecuteAsIdentifierTerm);

            createProcForReplicationClause.CanBe("FOR", "REPLICATION");

            createProcBody.CanBe("AS", createProcBodyBlock);
            createProcBody.CanBe("AS", "EXTERNAL", "NAME", createProcExternalName);
            createProcBody.CanBe(
                createProcNativeWithClause, "AS", "BEGIN", "ATOMIC", "WITH", "(", createProcNativeAtomicOptionList, ")",
                statementList, Optional(statementSeparatorList), "END");

            createProcNativeWithClause.CanBe("WITH", "NATIVE_COMPILATION", ",", "SCHEMABINDING", Optional(",", createProcExecuteAsClause));

            createProcNativeAtomicOptionList.Repeat(SeparatedBy(",", createProcNativeAtomicOption));
            nativeAtomicOnOffValue.OneOf("ON", "OFF");
            createProcNativeAtomicOption.CanBe("LANGUAGE", "=", expression);
            createProcNativeAtomicOption.CanBe("DELAYED_DURABILITY", "=", nativeAtomicOnOffValue);
            createProcNativeAtomicOption.CanBe("TRANSACTION", "ISOLATION", "LEVEL", "=", setTransactionIsolationLevel);

            createProcExternalName.CanBe(qualifiedName);

            createProcBodyBlock.CanBe(statementList, Optional(statementSeparatorList));
            createProcBodyBlock.CanBe(statementSeparatorList, statementList, Optional(statementSeparatorList));
            createProcBodyBlock.CanBe("BEGIN", statementList, Optional(statementSeparatorList), "END");
            createProcBodyBlock.CanBe(
                "BEGIN", "ATOMIC", "WITH", "(", createProcNativeAtomicOptionList, ")", statementList,
                Optional(statementSeparatorList), "END");

            createProcStatement.CanBe(createProcHead, createProcSignature, createProcBody);

            createFunctionHead.CanBe("CREATE", Optional("OR", "ALTER"), "FUNCTION");
            createFunctionHead.CanBe("ALTER", "FUNCTION");
            createFunctionName.CanBe(qualifiedName);

            createFunctionSignatureParameterListOpt.CanBe(Optional(createFunctionParameterList));
            createFunctionSignature.CanBe(
                createFunctionName,
                "(",
                createFunctionSignatureParameterListOpt,
                ")");

            createFunctionParameterList.Repeat(SeparatedBy(",", createFunctionParameter));
            createFunctionParameter.CanBe(variableReference, Optional("AS"), typeSpec);
            createFunctionParameter.CanBe(variableReference, Optional("AS"), typeSpec, createFunctionParameterOptionList);
            createFunctionParameterOptionList.Repeat(OneOrMore(createFunctionParameterOption));
            createFunctionParameterOption
                .CanBe("NULL")
                .Or("NOT", "NULL")
                .Or("=", expression)
                .Or("READONLY");

            createFunctionScalarReturnsClause.CanBe("RETURNS", typeSpec);
            createFunctionInlineTableReturnsClause.CanBe("RETURNS", "TABLE");
            createFunctionTableVariableReturnsClause.CanBe("RETURNS", createFunctionTableReturnDefinition);
            createFunctionTableReturnDefinition.CanBe(variableReference, "TABLE", "(", createFunctionTableReturnItemList, ")");
            createFunctionTableReturnItemList.Repeat(SeparatedBy(",", createFunctionTableReturnItem));
            createFunctionTableReturnItem.CanBe(createTableColumnDefinition);
            createFunctionTableReturnItem.CanBe(createTableComputedColumn);
            createFunctionTableReturnItem.CanBe(createTableConstraint);
            createFunctionTableReturnItem.CanBe(createTableTableIndex);

            createFunctionWithClause.CanBe("WITH", createFunctionOptionList);
            createFunctionOptionList.Repeat(SeparatedBy(",", createFunctionOption));
            createFunctionOption
                .CanBe(createProcExecuteAsClause)
                .OneOf("ENCRYPTION", "SCHEMABINDING")
                .Or("RETURNS", "NULL", "ON", "NULL", "INPUT")
                .Or("CALLED", "ON", "NULL", "INPUT")
                .Or("INLINE", "=", "ON")
                .Or("INLINE", "=", "OFF");

            createFunctionPreludeStatement.OneOf(
                createFunctionPreludeStatementNoLeadingWith,
                leadingWithStatement);
            createFunctionPreludeStatementNoLeadingWith.OneOf(createFunctionPreludeStatementNoLeadingWithAlternatives);
            createFunctionImplicitPreludeStatementNoLeadingWith.OneOf(createFunctionImplicitPreludeStatementNoLeadingWithAlternatives);
            createFunctionPreludeStatementList.OneOf(
                createFunctionPreludeStatement,
                Seq(createFunctionPreludeStatementList, statementSeparatorList, createFunctionPreludeStatement),
                Seq(createFunctionPreludeStatementList, createFunctionImplicitPreludeStatementNoLeadingWith));
            createFunctionPreludeBeforeReturnOpt.OneOf(
                EmptyTerm.Empty,
                createFunctionPreludeStatementList,
                Seq(createFunctionPreludeStatementList, statementSeparatorList));
            createFunctionBodyTrailingSeparatorsOpt.CanBe(Optional(statementSeparatorList));
            createFunctionScalarReturnStatement.CanBe("RETURN", expression);
            createFunctionTableVariableReturnStatement.CanBe("RETURN");

            createFunctionScalarBody.CanBe(
                "AS",
                "BEGIN",
                createFunctionPreludeBeforeReturnOpt,
                createFunctionScalarReturnStatement,
                createFunctionBodyTrailingSeparatorsOpt,
                "END");
            createFunctionInlineTableBody.CanBe("AS", "RETURN", queryExpression);
            createFunctionInlineTableBody.CanBe("AS", "RETURN", "(", withClause, queryExpression, ")");
            createFunctionTableVariableBody.CanBe(
                "AS",
                "BEGIN",
                createFunctionPreludeBeforeReturnOpt,
                createFunctionTableVariableReturnStatement,
                createFunctionBodyTrailingSeparatorsOpt,
                "END");

            createFunctionStatement.CanBe(
                createFunctionHead,
                createFunctionSignature,
                createFunctionScalarReturnsClause,
                createFunctionScalarBody);
            createFunctionStatement.CanBe(
                createFunctionHead,
                createFunctionSignature,
                createFunctionScalarReturnsClause,
                createFunctionWithClause,
                createFunctionScalarBody);
            createFunctionStatement.CanBe(
                createFunctionHead,
                createFunctionSignature,
                createFunctionInlineTableReturnsClause,
                createFunctionInlineTableBody);
            createFunctionStatement.CanBe(
                createFunctionHead,
                createFunctionSignature,
                createFunctionInlineTableReturnsClause,
                createFunctionWithClause,
                createFunctionInlineTableBody);
            createFunctionStatement.CanBe(
                createFunctionHead,
                createFunctionSignature,
                createFunctionTableVariableReturnsClause,
                createFunctionTableVariableBody);
            createFunctionStatement.CanBe(
                createFunctionHead,
                createFunctionSignature,
                createFunctionTableVariableReturnsClause,
                createFunctionWithClause,
                createFunctionTableVariableBody);

            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                viewColumnComment.CanBe("COMMENT", Choice(stringLiteral, unicodeStringLiteral));
                viewColumnCommentOpt.CanBe(Optional(viewColumnComment));
                viewColumnDefinition.CanBe(strictIdentifierTerm, viewColumnCommentOpt);
                viewColumnDefinitionList.Repeat(SeparatedBy(",", viewColumnDefinition));
                createViewColumnList.CanBe("(", viewColumnDefinitionList, ")");
            }
            else
            {
                viewColumnIdentifierList.Repeat(SeparatedBy(",", strictIdentifierTerm));
                createViewColumnList.CanBe("(", viewColumnIdentifierList, ")");
            }

            createViewOptionClause.CanBe("WITH", createViewOptionList);
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                createViewOptionClause.CanBe(createViewOption);
            }

            createViewQuery.CanBe(Optional(withClause), queryExpression);
            createViewBody.CanBe("AS", createViewQuery, createViewCheckOptionOpt);
            createViewCheckOptionOpt.CanBe(Optional(withCheckOptionStart, "CHECK", "OPTION"));
            createViewStatement.CanBe(createViewHead, qualifiedName, Optional(createViewColumnList), createViewBody);
            createViewStatement.CanBe(createViewHead, qualifiedName, Optional(createViewColumnList), createViewOptionClause, createViewBody);
            createViewOptionList.Repeat(SeparatedBy(",", createViewOption));
            createViewOption.OneOf("ENCRYPTION", "SCHEMABINDING", "VIEW_METADATA");
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                createViewOption.CanBe("COMMENT", "=", Choice(stringLiteral, unicodeStringLiteral));
            }
        }
    }
}
