using static DSLKIT.GrammarExamples.MsSql.SqlRule;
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
                .CanBe("NAME");

            gb.Rule(ExecuteStatement).OneOf(
                [Choice("EXEC", "EXECUTE"), ExecuteModuleCall], [Choice("EXEC", "EXECUTE"), ExecuteDynamicCall],
                [Choice("EXEC", "EXECUTE"), ExecuteAsContext]);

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
            gb.Rule(ExecuteArgValue).OneOf([Expression], [VariableReference, Choice("OUTPUT", "OUT")]);

            gb.Rule(ExecuteWithOptions).CanBe("WITH", ExecuteOptionList);
            gb.Rule(ExecuteOptionList).Repeat(SeparatedBy(",", ExecuteOption));
            gb.Rule(ExecuteOption).OneOf(
                ["RECOMPILE"], ["RESULT", "SETS", "UNDEFINED"], ["RESULT", "SETS", "NONE"],
                ["RESULT", "SETS", Parens(ExecuteResultSetsDefList)]);
            gb.Rule(ExecuteResultSetsDefList).Repeat(SeparatedBy(",", ExecuteResultSetsDef));
            gb.Rule(ExecuteResultSetsDef).OneOf(
                [Parens(ExecuteColumnDefList)], ["AS", Choice("OBJECT", "TYPE"), QualifiedName],
                ["AS", "FOR", "XML"]);
            gb.Rule(ExecuteColumnDefList).Repeat(SeparatedBy(",", ExecuteColumnDef));
            gb.Rule(ExecuteColumnDef)
                .CanBe(ExecuteIdentifierTerm, TypeSpec, Optional("COLLATE", StrictIdentifierTerm))
                .Or(ExecuteIdentifierTerm, TypeSpec, Optional("COLLATE", StrictIdentifierTerm), ExecuteNullability);
            gb.Rule(ExecuteNullability).OneOf(["NULL"], ["NOT", "NULL"]);

            gb.Rule(ExecuteDynamicCall)
                .CanBe(Parens(Expression), Optional(ExecuteAsContext))
                .Or(Parens(Expression), Optional(ExecuteAsContext), ExecuteAtClause)
                .Or(Parens(Expression, ExecuteLinkedArgList), Optional(ExecuteAsContext))
                .Or(Parens(Expression, ExecuteLinkedArgList), Optional(ExecuteAsContext), ExecuteAtClause);
            gb.Rule(ExecuteLinkedArgList).OneOf([",", ExecuteLinkedArg], [ExecuteLinkedArgList, ",", ExecuteLinkedArg]);
            gb.Rule(ExecuteLinkedArg).OneOf([Expression], [VariableReference, Choice("OUTPUT", "OUT")]);
            gb.Rule(ExecuteAsContext).OneOf(
                ["AS", "LOGIN", "=", stringLiteral], ["AS", "USER", "=", stringLiteral],
                ["AS", "LOGIN", "=", UnicodeStringLiteral], ["AS", "USER", "=", UnicodeStringLiteral],
                ["AS", "LOGIN", "=", StrictIdentifierTerm], ["AS", "USER", "=", StrictIdentifierTerm]);
            gb.Rule(ExecuteAtClause).CanBe("AT", Optional("DATA_SOURCE"), ExecuteIdentifierTerm);

            gb.Rule(UseStatement).CanBe("USE", StrictIdentifierTerm);
        }
    }
}
