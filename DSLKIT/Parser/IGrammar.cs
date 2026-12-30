using System.Collections.Generic;
using DSLKIT.Ast;
using DSLKIT.Base;
using DSLKIT.NonTerminals;
using DSLKIT.Parser.ExtendedGrammar;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;

namespace DSLKIT.Parser
{
    public interface IGrammar
    {
        string Name { get; }
        INonTerminal Root { get; }
        IReadOnlyCollection<ITerminal> Terminals { get; }
        IReadOnlyCollection<INonTerminal> NonTerminals { get; }
        IReadOnlyCollection<Production> Productions { get; }
        IReadOnlyCollection<ExProduction> ExProductions { get; }
        IReadOnlyCollection<RuleSet> RuleSets { get; }
        IReadOnlyDictionary<IExNonTerminal, IReadOnlyCollection<ITerm>> Firsts { get; }
        IReadOnlyDictionary<IExNonTerminal, IReadOnlyCollection<ITerm>> Follows { get; }
        TranslationTable TranslationTable { get; }
        ActionAndGotoTable ActionAndGotoTable { get; }
        IEofTerminal Eof { get; }
        IAstBindings AstBindings { get; }
        IReadOnlyDictionary<KeywordTerminal, IdentifierTerminal>? ContextualKeywords => null;
    }
}
