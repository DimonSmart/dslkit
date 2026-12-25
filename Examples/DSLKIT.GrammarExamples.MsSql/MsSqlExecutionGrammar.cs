using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlExecutionGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(ExecuteIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME");

            gb.Rule(ExecuteStatement)
                .CanBe("EXEC", ExecuteModuleCall)
                .Or("EXECUTE", ExecuteModuleCall)
                .Or("EXEC", ExecuteDynamicCall)
                .Or("EXECUTE", ExecuteDynamicCall)
                .Or("EXEC", ExecuteAsContext)
                .Or("EXECUTE", ExecuteAsContext);

            gb.Rule(ExecuteModuleCall).CanBe(ExecuteModuleCallCore, Optional(ExecuteWithOptions));
            gb.Rule(ExecuteModuleCallCore)
                .CanBe(Optional(ExecuteReturnAssignment), ExecuteModuleTarget)
                .Or(Optional(ExecuteReturnAssignment), ExecuteModuleTarget, ExecuteArgList);
            gb.Rule(ExecuteReturnAssignment).CanBe(VariableReference, "=");
            gb.Rule(ExecuteModuleTarget)
                .CanBe(QualifiedName)
                .Or(VariableReference);

            gb.Rule(ExecuteArgList).Repeat(SeparatedBy(",", ExecuteArg));
            gb.Rule(ExecuteArg).CanBe(Optional(ExecuteArgNamePrefix), ExecuteArgValue);
            gb.Rule(ExecuteArgNamePrefix).CanBe(VariableReference, "=");
            gb.Rule(ExecuteArgValue)
                .CanBe(Expression)
                .Or(VariableReference, Choice("OUTPUT", "OUT"));

            gb.Rule(ExecuteWithOptions).CanBe("WITH", ExecuteOptionList);
            gb.Rule(ExecuteOptionList).Repeat(SeparatedBy(",", ExecuteOption));
            gb.Rule(ExecuteOption)
                .CanBe("RECOMPILE")
                .Or("RESULT", "SETS", "UNDEFINED")
                .Or("RESULT", "SETS", "NONE")
                .Or("RESULT", "SETS", "(", ExecuteResultSetsDefList, ")");
            gb.Rule(ExecuteResultSetsDefList).Repeat(SeparatedBy(",", ExecuteResultSetsDef));
            gb.Rule(ExecuteResultSetsDef)
                .CanBe("(", ExecuteColumnDefList, ")")
                .Or("AS", Choice("OBJECT", "TYPE"), QualifiedName)
                .Or("AS", "FOR", "XML");
            gb.Rule(ExecuteColumnDefList).Repeat(SeparatedBy(",", ExecuteColumnDef));
            gb.Rule(ExecuteColumnDef)
                .CanBe(ExecuteIdentifierTerm, TypeSpec, Optional("COLLATE", StrictIdentifierTerm))
                .Or(ExecuteIdentifierTerm, TypeSpec, Optional("COLLATE", StrictIdentifierTerm), ExecuteNullability);
            gb.Rule(ExecuteNullability)
                .CanBe("NULL")
                .Or("NOT", "NULL");

            gb.Rule(ExecuteDynamicCall)
                .CanBe("(", Expression, ")", Optional(ExecuteAsContext))
                .Or("(", Expression, ")", Optional(ExecuteAsContext), ExecuteAtClause)
                .Or("(", Expression, ExecuteLinkedArgList, ")", Optional(ExecuteAsContext))
                .Or("(", Expression, ExecuteLinkedArgList, ")", Optional(ExecuteAsContext), ExecuteAtClause);
            gb.Rule(ExecuteLinkedArgList)
                .CanBe(",", ExecuteLinkedArg)
                .Or(ExecuteLinkedArgList, ",", ExecuteLinkedArg);
            gb.Rule(ExecuteLinkedArg)
                .CanBe(Expression)
                .Or(VariableReference, Choice("OUTPUT", "OUT"));
            gb.Rule(ExecuteAsContext)
                .CanBe("AS", "LOGIN", "=", stringLiteral)
                .Or("AS", "USER", "=", stringLiteral)
                .Or("AS", "LOGIN", "=", UnicodeStringLiteral)
                .Or("AS", "USER", "=", UnicodeStringLiteral)
                .Or("AS", "LOGIN", "=", StrictIdentifierTerm)
                .Or("AS", "USER", "=", StrictIdentifierTerm);
            gb.Rule(ExecuteAtClause).CanBe("AT", Optional("DATA_SOURCE"), ExecuteIdentifierTerm);

            gb.Rule(UseStatement).CanBe("USE", StrictIdentifierTerm);
        }
    }
}
