using static DSLKIT.GrammarExamples.MsSql.SqlRule;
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

            gb.Rule(CreateProcKeyword).CanBe(Choice("PROC", "PROCEDURE"));

            gb.Rule(CreateProcHead).OneOf(
                ["CREATE", Optional("OR", "ALTER"), CreateProcKeyword], ["ALTER", CreateProcKeyword]);

            gb.Rule(CreateProcName).CanBe(QualifiedName, Optional(";", number));

            gb.Rule(CreateProcSignatureParameterListOpt).CanBe(Optional(CreateProcParameterList));
            gb.Rule(CreateProcSignatureWithClauseOpt).CanBe(Optional(CreateProcWithClause));
            gb.Rule(CreateProcSignatureForReplicationOpt).CanBe(Optional(CreateProcForReplicationClause));
            gb.Rule(CreateProcSignature).CanBe(CreateProcName, CreateProcSignatureParameterListOpt, CreateProcSignatureWithClauseOpt, CreateProcSignatureForReplicationOpt);

            gb.Rule(CreateProcParameterList).Repeat(SeparatedBy(",", CreateProcParameter));
            gb.Rule(CreateProcParameter).CanBe(
                VariableReference, Optional("AS"), TypeSpec, Optional(CreateProcParameterOptionList));
            gb.Rule(CreateProcParameterOptionList).Repeat(OneOrMore(CreateProcParameterOption));
            gb.Rule(CreateProcParameterOption).OneOf(
                ["VARYING"], ["NULL"], ["NOT", "NULL"], ["=", Expression], ["OUT"], ["OUTPUT"], ["READONLY"]);

            gb.Rule(CreateProcWithClause).CanBe("WITH", CreateProcOptionList);
            gb.Rule(CreateProcOptionList).Repeat(SeparatedBy(",", CreateProcOption));
            gb.Rule(CreateProcOption)
                .CanBe(CreateProcExecuteAsClause)
                .CanBe(Choice("ENCRYPTION", "RECOMPILE", "NATIVE_COMPILATION", "SCHEMABINDING"));

            gb.Rule(ProcExecuteAsIdentifierTerm).CanBe(StrictIdentifierTerm);
            gb.Rule(CreateProcExecuteAsClause).CanBe(
                "EXECUTE", "AS",
                Choice("CALLER", "SELF", "OWNER", stringLiteral, UnicodeStringLiteral, ProcExecuteAsIdentifierTerm));

            gb.Rule(CreateProcForReplicationClause).CanBe("FOR", "REPLICATION");

            gb.Rule(CreateProcBody).OneOf(
                ["AS", CreateProcBodyBlock], ["AS", "EXTERNAL", "NAME", CreateProcExternalName],
                [CreateProcNativeWithClause, "AS", "BEGIN", "ATOMIC", "WITH", Parens(CreateProcNativeAtomicOptionList), StatementList, Optional(StatementSeparatorList), "END"]);

            gb.Rule(CreateProcNativeWithClause).CanBe("WITH", "NATIVE_COMPILATION", ",", "SCHEMABINDING", Optional(",", CreateProcExecuteAsClause));

            gb.Rule(CreateProcNativeAtomicOptionList).Repeat(SeparatedBy(",", CreateProcNativeAtomicOption));
            gb.Rule(NativeAtomicOnOffValue).CanBe(Choice("ON", "OFF"));
            gb.Rule(CreateProcNativeAtomicOption).OneOf(
                ["LANGUAGE", "=", Expression], ["DELAYED_DURABILITY", "=", NativeAtomicOnOffValue],
                ["TRANSACTION", "ISOLATION", "LEVEL", "=", SetTransactionIsolationLevel]);

            gb.Rule(CreateProcExternalName).CanBe(QualifiedName);

            gb.Rule(CreateProcBodyBlock).OneOf(
                [StatementList, Optional(StatementSeparatorList)],
                [StatementSeparatorList, StatementList, Optional(StatementSeparatorList)],
                ["BEGIN", StatementList, Optional(StatementSeparatorList), "END"],
                ["BEGIN", "ATOMIC", "WITH", Parens(CreateProcNativeAtomicOptionList), StatementList, Optional(StatementSeparatorList), "END"]);

            gb.Rule(CreateProcStatement).CanBe(CreateProcHead, CreateProcSignature, CreateProcBody);

            gb.Rule(CreateFunctionHead).OneOf(["CREATE", Optional("OR", "ALTER"), "FUNCTION"], ["ALTER", "FUNCTION"]);
            gb.Rule(CreateFunctionName).CanBe(QualifiedName);

            gb.Rule(CreateFunctionSignatureParameterListOpt).CanBe(Optional(CreateFunctionParameterList));
            gb.Rule(CreateFunctionSignature).CanBe(CreateFunctionName, Parens(CreateFunctionSignatureParameterListOpt));

            gb.Rule(CreateFunctionParameterList).Repeat(SeparatedBy(",", CreateFunctionParameter));
            gb.Rule(CreateFunctionParameter)
                .CanBe(VariableReference, Optional("AS"), TypeSpec)
                .Or(VariableReference, Optional("AS"), TypeSpec, CreateFunctionParameterOptionList);
            gb.Rule(CreateFunctionParameterOptionList).Repeat(OneOrMore(CreateFunctionParameterOption));
            gb.Rule(CreateFunctionParameterOption).OneOf(["NULL"], ["NOT", "NULL"], ["=", Expression], ["READONLY"]);

            gb.Rule(CreateFunctionScalarReturnsClause).CanBe("RETURNS", TypeSpec);
            gb.Rule(CreateFunctionInlineTableReturnsClause).CanBe("RETURNS", "TABLE");
            gb.Rule(CreateFunctionTableVariableReturnsClause).CanBe("RETURNS", CreateFunctionTableReturnDefinition);
            gb.Rule(CreateFunctionTableReturnDefinition).CanBe(
                VariableReference, "TABLE", Parens(CreateFunctionTableReturnItemList));
            gb.Rule(CreateFunctionTableReturnItemList).Repeat(SeparatedBy(",", CreateFunctionTableReturnItem));
            gb.Rule(CreateFunctionTableReturnItem)
                .CanBe(CreateTableColumnDefinition)
                .Or(CreateTableComputedColumn)
                .Or(CreateTableConstraint)
                .Or(CreateTableTableIndex);

            gb.Rule(CreateFunctionWithClause).CanBe("WITH", CreateFunctionOptionList);
            gb.Rule(CreateFunctionOptionList).Repeat(SeparatedBy(",", CreateFunctionOption));
            gb.Rule(CreateFunctionOption).OneOf(
                [CreateProcExecuteAsClause], [Choice("ENCRYPTION", "SCHEMABINDING")],
                ["RETURNS", "NULL", "ON", "NULL", "INPUT"], ["CALLED", "ON", "NULL", "INPUT"],
                ["INLINE", "=", "ON"], ["INLINE", "=", "OFF"]);

            gb.Rule(CreateFunctionPreludeStatement).CanBe(Choice(CreateFunctionPreludeStatementNoLeadingWith, LeadingWithStatement));
            gb.Rule(CreateFunctionPreludeStatementNoLeadingWith).CanBe(Choice(createFunctionPreludeStatementNoLeadingWithAlternatives));
            gb.Rule(CreateFunctionImplicitPreludeStatementNoLeadingWith).CanBe(Choice(createFunctionImplicitPreludeStatementNoLeadingWithAlternatives));
            gb.Rule(CreateFunctionPreludeStatementList).OneOf(
                [CreateFunctionPreludeStatement],
                [CreateFunctionPreludeStatementList, StatementSeparatorList, CreateFunctionPreludeStatement],
                [CreateFunctionPreludeStatementList, CreateFunctionImplicitPreludeStatementNoLeadingWith]);
            gb.Rule(CreateFunctionPreludeBeforeReturnOpt).OneOf([], [CreateFunctionPreludeStatementList], [CreateFunctionPreludeStatementList, StatementSeparatorList]);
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
            gb.Rule(CreateFunctionInlineTableBody).OneOf(
                ["AS", "RETURN", QueryExpression], ["AS", "RETURN", Parens(WithClause, QueryExpression)]);
            gb.Rule(CreateFunctionTableVariableBody).CanBe(
                "AS",
                "BEGIN",
                CreateFunctionPreludeBeforeReturnOpt,
                CreateFunctionTableVariableReturnStatement,
                CreateFunctionBodyTrailingSeparatorsOpt,
                "END");

            gb.Rule(CreateFunctionStatement).CanBe(
                CreateFunctionHead, CreateFunctionSignature,
                Choice(
                    Seq(CreateFunctionScalarReturnsClause, Optional(CreateFunctionWithClause), CreateFunctionScalarBody),
                    Seq(CreateFunctionInlineTableReturnsClause, Optional(CreateFunctionWithClause), CreateFunctionInlineTableBody),
                    Seq(CreateFunctionTableVariableReturnsClause, Optional(CreateFunctionWithClause), CreateFunctionTableVariableBody)));

            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(ViewColumnComment).CanBe("COMMENT", Choice(stringLiteral, UnicodeStringLiteral));
                gb.Rule(ViewColumnCommentOpt).CanBe(Optional(ViewColumnComment));
                gb.Rule(ViewColumnDefinition).CanBe(StrictIdentifierTerm, ViewColumnCommentOpt);
                gb.Rule(ViewColumnDefinitionList).Repeat(SeparatedBy(",", ViewColumnDefinition));
                gb.Rule(CreateViewColumnList).CanBe(Parens(ViewColumnDefinitionList));
            }
            else
            {
                gb.Rule(ViewColumnIdentifierList).Repeat(SeparatedBy(",", StrictIdentifierTerm));
                gb.Rule(CreateViewColumnList).CanBe(Parens(ViewColumnIdentifierList));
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
            gb.Rule(CreateViewOption).CanBe(Choice("ENCRYPTION", "SCHEMABINDING", "VIEW_METADATA"));
            if (context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(CreateViewOption).CanBe("COMMENT", "=", Choice(stringLiteral, UnicodeStringLiteral));
            }
        }
    }
}
