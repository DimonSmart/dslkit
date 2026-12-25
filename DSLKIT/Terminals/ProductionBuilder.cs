using System;
using System.Collections.Generic;
using DSLKIT.Base;
using DSLKIT.NonTerminals;
using DSLKIT.Parser;
using DSLKIT.SpecialTerms;

namespace DSLKIT.Terminals
{
    internal sealed class ProductionBuilder(GrammarBuilder grammarBuilder)
    {
        internal IReadOnlyList<Production> Define(INonTerminal leftNonTerminal, object[] terms)
        {
            ArgumentNullException.ThrowIfNull(terms);
            var uniqueProductions = new HashSet<Production>();
            var defined = new List<Production>();
            foreach (var expandedTerms in ExpandInlinePatterns(terms))
            {
                var definition = BuildRuleDefinition(
                    expandedTerms.Length == 0 ? [EmptyTerm.Empty] : expandedTerms);
                var production = new Production(leftNonTerminal, definition);
                if (uniqueProductions.Add(production))
                    defined.Add(production);
            }
            return defined;
        }

        private List<object[]> ExpandInlinePatterns(object[] terms)
        {
            var expanded = new List<object[]> { Array.Empty<object>() };

            foreach (var term in terms)
            {
                List<object[]> variants;
                switch (term)
                {
                    case RulePattern pattern:
                        variants = ExpandInlinePatterns(pattern.Terms);
                        break;
                    case OptionalRulePattern optional:
                        variants = ExpandInlinePatterns(optional.Terms);
                        variants.Insert(0, Array.Empty<object>());
                        break;
                    case ChoiceRulePattern choice:
                        variants = new List<object[]>();
                        foreach (var alternative in choice.Alternatives)
                        {
                            variants.AddRange(ExpandInlinePatterns(new[] { alternative }));
                        }
                        break;
                    case RepetitionRulePattern repetition:
                        variants = new List<object[]>
                        {
                            new object[] { grammarBuilder.MaterializeRepetition(repetition) }
                        };
                        break;
                    case EmptyTerm _:
                        variants = new List<object[]> { Array.Empty<object>() };
                        break;
                    default:
                        variants = new List<object[]> { new[] { term } };
                        break;
                }

                var next = new List<object[]>();
                foreach (var prefix in expanded)
                {
                    foreach (var variant in variants)
                    {
                        var combination = new object[prefix.Length + variant.Length];
                        Array.Copy(prefix, 0, combination, 0, prefix.Length);
                        Array.Copy(variant, 0, combination, prefix.Length, variant.Length);
                        next.Add(combination);
                    }
                }

                expanded = next;
            }

            return expanded;
        }

        private List<ITerm> BuildRuleDefinition(params object[] terms)
        {
            var ruleDefinition = new List<ITerm>(terms.Length);

            foreach (var term in terms)
            {
                switch (term)
                {
                    case RulePattern pattern:
                        foreach (var nestedTerm in BuildRuleDefinition(pattern.Terms))
                        {
                            ruleDefinition.Add(nestedTerm);
                        }
                        break;
                    case string keyword:
                        ruleDefinition.Add(grammarBuilder.GetOrAddKeywordTerminal(keyword));
                        break;
                    case ITerminal terminal:
                        ruleDefinition.Add(grammarBuilder.AddTerminalBody(terminal));
                        break;
                    case Enum symbol:
                        ruleDefinition.Add(grammarBuilder.GetOrAddNonTerminal(grammarBuilder.GetEnumSymbolName(symbol)));
                        break;
                    case INonTerminal nonTerminal:
                        ruleDefinition.Add(grammarBuilder.AddNonTerminal(nonTerminal));
                        break;
                    case EmptyTerm _:
                        ruleDefinition.Add(EmptyTerm.Empty);
                        break;
                    default:
                        throw new InvalidOperationException(
                            "Rule definition contains no [Terminal, NonTerminal, string] object");
                }
            }

            return ruleDefinition;
        }
    }
}
