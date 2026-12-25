using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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

            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(CreateProcKeyword).OneOf("PROC", "PROCEDURE");

            gb.Rule(CreateProcHead)
                .CanBe("CREATE", Optional("OR", "ALTER"), CreateProcKeyword)
                .Or("ALTER", CreateProcKeyword);

            gb.Rule(CreateProcName).CanBe(QualifiedName, Optional(";", number));

            gb.Rule(CreateProcSignatureParameterListOpt).CanBe(Optional(CreateProcParameterList));
            gb.Rule(CreateProcSignatureWithClauseOpt).CanBe(Optional(CreateProcWithClause));
            gb.Rule(CreateProcSignatureForReplicationOpt).CanBe(Optional(CreateProcForReplicationClause));
            gb.Rule(CreateProcSignature).OneOf(
                Seq(CreateProcName, CreateProcSignatureParameterListOpt, CreateProcSignatureWithClauseOpt, CreateProcSignatureForReplicationOpt));

            gb.Rule(CreateProcParameterList).Repeat(SeparatedBy(",", CreateProcParameter));
            gb.Rule(CreateProcParameter)
                .CanBe(VariableReference, TypeSpec, Optional(CreateProcParameterOptionList))
                .Or(VariableReference, "AS", TypeSpec, Optional(CreateProcParameterOptionList));
            gb.Rule(CreateProcParameterOptionList).Repeat(OneOrMore(CreateProcParameterOption));
            gb.Rule(CreateProcParameterOption)
                .CanBe("VARYING")
                .Or("NULL")
                .Or("NOT", "NULL")
                .Or("=", Expression)
                .Or("OUT")
                .Or("OUTPUT")
                .Or("READONLY");

            gb.Rule(CreateProcWithClause).CanBe("WITH", CreateProcOptionList);
            gb.Rule(CreateProcOptionList).Repeat(SeparatedBy(",", CreateProcOption));
            gb.Rule(CreateProcOption)
                .CanBe(CreateProcExecuteAsClause)
                .OneOf("ENCRYPTION", "RECOMPILE", "NATIVE_COMPILATION", "SCHEMABINDING");

            gb.Rule(ProcExecuteAsIdentifierTerm).OneOf(StrictIdentifierTerm);
            gb.Rule(CreateProcExecuteAsClause)
                .CanBe("EXECUTE", "AS", "CALLER")
                .Or("EXECUTE", "AS", "SELF")
                .Or("EXECUTE", "AS", "OWNER")
                .Or("EXECUTE", "AS", stringLiteral)
                .Or("EXECUTE", "AS", UnicodeStringLiteral)
                .Or("EXECUTE", "AS", ProcExecuteAsIdentifierTerm);

            gb.Rule(CreateProcForReplicationClause).CanBe("FOR", "REPLICATION");

            gb.Rule(CreateProcBody)
                .CanBe("AS", CreateProcBodyBlock)
                .Or("AS", "EXTERNAL", "NAME", CreateProcExternalName)
                .Or(
                    CreateProcNativeWithClause, "AS", "BEGIN", "ATOMIC", "WITH", "(", CreateProcNativeAtomicOptionList, ")",
                    StatementList, Optional(StatementSeparatorList), "END");

            gb.Rule(CreateProcNativeWithClause).CanBe("WITH", "NATIVE_COMPILATION", ",", "SCHEMABINDING", Optional(",", CreateProcExecuteAsClause));

            gb.Rule(CreateProcNativeAtomicOptionList).Repeat(SeparatedBy(",", CreateProcNativeAtomicOption));
            gb.Rule(NativeAtomicOnOffValue).OneOf("ON", "OFF");
            gb.Rule(CreateProcNativeAtomicOption)
                .CanBe("LANGUAGE", "=", Expression)
                .Or("DELAYED_DURABILITY", "=", NativeAtomicOnOffValue)
                .Or("TRANSACTION", "ISOLATION", "LEVEL", "=", SetTransactionIsolationLevel);

            gb.Rule(CreateProcExternalName).CanBe(QualifiedName);

            gb.Rule(CreateProcBodyBlock)
                .CanBe(StatementList, Optional(StatementSeparatorList))
                .Or(StatementSeparatorList, StatementList, Optional(StatementSeparatorList))
                .Or("BEGIN", StatementList, Optional(StatementSeparatorList), "END")
                .Or(
                    "BEGIN", "ATOMIC", "WITH", "(", CreateProcNativeAtomicOptionList, ")", StatementList,
                    Optional(StatementSeparatorList), "END");

            gb.Rule(CreateProcStatement).CanBe(CreateProcHead, CreateProcSignature, CreateProcBody);

            gb.Rule(CreateFunctionHead)
                .CanBe("CREATE", Optional("OR", "ALTER"), "FUNCTION")
                .Or("ALTER", "FUNCTION");
            gb.Rule(CreateFunctionName).CanBe(QualifiedName);

            gb.Rule(CreateFunctionSignatureParameterListOpt).CanBe(Optional(CreateFunctionParameterList));
            gb.Rule(CreateFunctionSignature).CanBe(
                CreateFunctionName,
                "(",
                CreateFunctionSignatureParameterListOpt,
                ")");

            gb.Rule(CreateFunctionParameterList).Repeat(SeparatedBy(",", CreateFunctionParameter));
            gb.Rule(CreateFunctionParameter)
                .CanBe(VariableReference, Optional("AS"), TypeSpec)
                .Or(VariableReference, Optional("AS"), TypeSpec, CreateFunctionParameterOptionList);
            gb.Rule(CreateFunctionParameterOptionList).Repeat(OneOrMore(CreateFunctionParameterOption));
            gb.Rule(CreateFunctionParameterOption)
                .CanBe("NULL")
                .Or("NOT", "NULL")
                .Or("=", Expression)
                .Or("READONLY");

            gb.Rule(CreateFunctionScalarReturnsClause).CanBe("RETURNS", TypeSpec);
            gb.Rule(CreateFunctionInlineTableReturnsClause).CanBe("RETURNS", "TABLE");
            gb.Rule(CreateFunctionTableVariableReturnsClause).CanBe("RETURNS", CreateFunctionTableReturnDefinition);
            gb.Rule(CreateFunctionTableReturnDefinition).CanBe(VariableReference, "TABLE", "(", CreateFunctionTableReturnItemList, ")");
            gb.Rule(CreateFunctionTableReturnItemList).Repeat(SeparatedBy(",", CreateFunctionTableReturnItem));
            gb.Rule(CreateFunctionTableReturnItem)
                .CanBe(CreateTableColumnDefinition)
                .Or(CreateTableComputedColumn)
                .Or(CreateTableConstraint)
                .Or(CreateTableTableIndex);

            gb.Rule(CreateFunctionWithClause).CanBe("WITH", CreateFunctionOptionList);
            gb.Rule(CreateFunctionOptionList).Repeat(SeparatedBy(",", CreateFunctionOption));
            gb.Rule(CreateFunctionOption)
                .CanBe(CreateProcExecuteAsClause)
                .OneOf("ENCRYPTION", "SCHEMABINDING")
                .Or("RETURNS", "NULL", "ON", "NULL", "INPUT")
                .Or("CALLED", "ON", "NULL", "INPUT")
                .Or("INLINE", "=", "ON")
                .Or("INLINE", "=", "OFF");

            gb.Rule(CreateFunctionPreludeStatement).OneOf(
                CreateFunctionPreludeStatementNoLeadingWith,
                LeadingWithStatement);
            gb.Rule(CreateFunctionPreludeStatementNoLeadingWith).OneOf(createFunctionPreludeStatementNoLeadingWithAlternatives);
            gb.Rule(CreateFunctionImplicitPreludeStatementNoLeadingWith).OneOf(createFunctionImplicitPreludeStatementNoLeadingWithAlternatives);
            gb.Rule(CreateFunctionPreludeStatementList).OneOf(
                CreateFunctionPreludeStatement,
                Seq(CreateFunctionPreludeStatementList, StatementSeparatorList, CreateFunctionPreludeStatement),
                Seq(CreateFunctionPreludeStatementList, CreateFunctionImplicitPreludeStatementNoLeadingWith));
            gb.Rule(CreateFunctionPreludeBeforeReturnOpt).OneOf(
                EmptyTerm.Empty,
                CreateFunctionPreludeStatementList,
                Seq(CreateFunctionPreludeStatementList, StatementSeparatorList));
            gb.Rule(CreateFunctionBodyTrailingSeparatorsOpt).CanBe(Optional(StatementSeparatorList));
            gb.Rule(CreateFunctionScalarReturnStatement).CanBe("RETURN", Expression);
            gb.Rule(CreateFunctionTableVariableReturnStatement).CanBe("RETURN");

            gb.Rule(CreateFunctionScalarBody).CanBe(
                "AS",
                "BEGIN",
                CreateFunctionPreludeBeforeReturnOpt,
                CreateFunctionScalarReturnStatement,
                CreateFunctionBodyTrailingSeparatorsOpt,
                "END");
            gb.Rule(CreateFunctionInlineTableBody)
                .CanBe("AS", "RETURN", QueryExpression)
                .Or("AS", "RETURN", "(", WithClause, QueryExpression, ")");
            gb.Rule(CreateFunctionTableVariableBody).CanBe(
                "AS",
                "BEGIN",
                CreateFunctionPreludeBeforeReturnOpt,
                CreateFunctionTableVariableReturnStatement,
                CreateFunctionBodyTrailingSeparatorsOpt,
                "END");

            gb.Rule(CreateFunctionStatement)
                .CanBe(
                    CreateFunctionHead,
                    CreateFunctionSignature,
                    CreateFunctionScalarReturnsClause,
                    CreateFunctionScalarBody)
                .Or(
                    CreateFunctionHead,
                    CreateFunctionSignature,
                    CreateFunctionScalarReturnsClause,
                    CreateFunctionWithClause,
                    CreateFunctionScalarBody)
                .Or(
                    CreateFunctionHead,
                    CreateFunctionSignature,
                    CreateFunctionInlineTableReturnsClause,
                    CreateFunctionInlineTableBody)
                .Or(
                    CreateFunctionHead,
                    CreateFunctionSignature,
                    CreateFunctionInlineTableReturnsClause,
                    CreateFunctionWithClause,
                    CreateFunctionInlineTableBody)
                .Or(
                    CreateFunctionHead,
                    CreateFunctionSignature,
                    CreateFunctionTableVariableReturnsClause,
                    CreateFunctionTableVariableBody)
                .Or(
                    CreateFunctionHead,
                    CreateFunctionSignature,
                    CreateFunctionTableVariableReturnsClause,
                    CreateFunctionWithClause,
                    CreateFunctionTableVariableBody);

            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(ViewColumnComment).CanBe("COMMENT", Choice(stringLiteral, UnicodeStringLiteral));
                gb.Rule(ViewColumnCommentOpt).CanBe(Optional(ViewColumnComment));
                gb.Rule(ViewColumnDefinition).CanBe(StrictIdentifierTerm, ViewColumnCommentOpt);
                gb.Rule(ViewColumnDefinitionList).Repeat(SeparatedBy(",", ViewColumnDefinition));
                gb.Rule(CreateViewColumnList).CanBe("(", ViewColumnDefinitionList, ")");
            }
            else
            {
                gb.Rule(ViewColumnIdentifierList).Repeat(SeparatedBy(",", StrictIdentifierTerm));
                gb.Rule(CreateViewColumnList).CanBe("(", ViewColumnIdentifierList, ")");
            }

            gb.Rule(CreateViewOptionClause).CanBe("WITH", CreateViewOptionList);
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(CreateViewOptionClause).CanBe(CreateViewOption);
            }

            gb.Rule(CreateViewQuery).CanBe(Optional(WithClause), QueryExpression);
            gb.Rule(CreateViewBody).CanBe("AS", CreateViewQuery, CreateViewCheckOptionOpt);
            gb.Rule(CreateViewCheckOptionOpt).CanBe(Optional(withCheckOptionStart, "CHECK", "OPTION"));
            gb.Rule(CreateViewStatement)
                .CanBe(CreateViewHead, QualifiedName, Optional(CreateViewColumnList), CreateViewBody)
                .Or(CreateViewHead, QualifiedName, Optional(CreateViewColumnList), CreateViewOptionClause, CreateViewBody);
            gb.Rule(CreateViewOptionList).Repeat(SeparatedBy(",", CreateViewOption));
            gb.Rule(CreateViewOption).OneOf("ENCRYPTION", "SCHEMABINDING", "VIEW_METADATA");
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(CreateViewOption).CanBe("COMMENT", "=", Choice(stringLiteral, UnicodeStringLiteral));
            }
        }
    }
}
