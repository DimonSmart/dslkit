using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlExecutionGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var executeStatement = gb.Rule("ExecuteStatement");
            var executeModuleCall = gb.Rule("ExecuteModuleCall");
            var executeModuleCallCore = gb.Rule("ExecuteModuleCallCore");
            var executeWithOptions = gb.Rule("ExecuteWithOptions");
            var executeDynamicCall = gb.Rule("ExecuteDynamicCall");
            var executeAsContext = gb.Rule("ExecuteAsContext");
            var executeAtClause = gb.Rule("ExecuteAtClause");
            var executeReturnAssignment = gb.Rule("ExecuteReturnAssignment");
            var executeModuleTarget = gb.Rule("ExecuteModuleTarget");
            var executeArgList = gb.Rule("ExecuteArgList");
            var executeArg = gb.Rule("ExecuteArg");
            var executeArgNamePrefix = gb.Rule("ExecuteArgNamePrefix");
            var executeArgValue = gb.Rule("ExecuteArgValue");
            var executeOptionList = gb.Rule("ExecuteOptionList");
            var executeOption = gb.Rule("ExecuteOption");
            var executeResultSetsDefList = gb.Rule("ExecuteResultSetsDefList");
            var executeResultSetsDef = gb.Rule("ExecuteResultSetsDef");
            var executeColumnDefList = gb.Rule("ExecuteColumnDefList");
            var executeColumnDef = gb.Rule("ExecuteColumnDef");
            var executeNullability = gb.Rule("ExecuteNullability");
            var executeLinkedArgList = gb.Rule("ExecuteLinkedArgList");
            var executeLinkedArg = gb.Rule("ExecuteLinkedArg");
            var useStatement = gb.Rule("UseStatement");
            var expression = gb.Rule("Expression");
            var qualifiedName = gb.Rule("QualifiedName");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var typeSpec = gb.Rule("TypeSpec");
            var unicodeStringLiteral = gb.Rule("UnicodeStringLiteral");
            var variableReference = gb.Rule("VariableReference");
            var stringLiteral = context.StringLiteralTerminal;
            var executeIdentifierTerm = gb.Rule("ExecuteIdentifierTerm");

            executeIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME");

            executeStatement
                .CanBe("EXEC", executeModuleCall)
                .Or("EXECUTE", executeModuleCall)
                .Or("EXEC", executeDynamicCall)
                .Or("EXECUTE", executeDynamicCall)
                .Or("EXEC", executeAsContext)
                .Or("EXECUTE", executeAsContext);

            executeModuleCall.CanBe(executeModuleCallCore, Optional(executeWithOptions));
            executeModuleCallCore.CanBe(Optional(executeReturnAssignment), executeModuleTarget);
            executeModuleCallCore.CanBe(Optional(executeReturnAssignment), executeModuleTarget, executeArgList);
            executeReturnAssignment.CanBe(variableReference, "=");
            executeModuleTarget.CanBe(qualifiedName);
            executeModuleTarget.CanBe(variableReference);

            executeArgList.Repeat(SeparatedBy(",", executeArg));
            executeArg.CanBe(Optional(executeArgNamePrefix), executeArgValue);
            executeArgNamePrefix.CanBe(variableReference, "=");
            executeArgValue.CanBe(expression);
            executeArgValue.CanBe(variableReference, Choice("OUTPUT", "OUT"));

            executeWithOptions.CanBe("WITH", executeOptionList);
            executeOptionList.Repeat(SeparatedBy(",", executeOption));
            executeOption
                .CanBe("RECOMPILE")
                .Or("RESULT", "SETS", "UNDEFINED")
                .Or("RESULT", "SETS", "NONE")
                .Or("RESULT", "SETS", "(", executeResultSetsDefList, ")");
            executeResultSetsDefList.Repeat(SeparatedBy(",", executeResultSetsDef));
            executeResultSetsDef.CanBe("(", executeColumnDefList, ")");
            executeResultSetsDef.CanBe("AS", Choice("OBJECT", "TYPE"), qualifiedName);
            executeResultSetsDef.CanBe("AS", "FOR", "XML");
            executeColumnDefList.Repeat(SeparatedBy(",", executeColumnDef));
            executeColumnDef.CanBe(executeIdentifierTerm, typeSpec, Optional("COLLATE", strictIdentifierTerm));
            executeColumnDef.CanBe(executeIdentifierTerm, typeSpec, Optional("COLLATE", strictIdentifierTerm), executeNullability);
            executeNullability
                .CanBe("NULL")
                .Or("NOT", "NULL");

            executeDynamicCall.CanBe("(", expression, ")", Optional(executeAsContext));
            executeDynamicCall.CanBe("(", expression, ")", Optional(executeAsContext), executeAtClause);
            executeDynamicCall.CanBe("(", expression, executeLinkedArgList, ")", Optional(executeAsContext));
            executeDynamicCall.CanBe("(", expression, executeLinkedArgList, ")", Optional(executeAsContext), executeAtClause);
            executeLinkedArgList.CanBe(",", executeLinkedArg);
            executeLinkedArgList.CanBe(executeLinkedArgList, ",", executeLinkedArg);
            executeLinkedArg.CanBe(expression);
            executeLinkedArg.CanBe(variableReference, Choice("OUTPUT", "OUT"));
            executeAsContext
                .CanBe("AS", "LOGIN", "=", stringLiteral)
                .Or("AS", "USER", "=", stringLiteral)
                .Or("AS", "LOGIN", "=", unicodeStringLiteral)
                .Or("AS", "USER", "=", unicodeStringLiteral)
                .Or("AS", "LOGIN", "=", strictIdentifierTerm)
                .Or("AS", "USER", "=", strictIdentifierTerm);
            executeAtClause.CanBe("AT", Optional("DATA_SOURCE"), executeIdentifierTerm);

            useStatement.CanBe("USE", strictIdentifierTerm);
        }
    }
}
