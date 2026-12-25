namespace DSLKIT.Terminals;

/// <summary>Composable EBNF patterns, independent of any grammar builder.</summary>
public static class GrammarPatterns
{
    public static RulePattern Seq(params object[] terms) => new(terms);

    public static OptionalRulePattern Optional(params object[] terms) => new(terms);

    public static ChoiceRulePattern Choice(params object[] alternatives) => new(alternatives);

    /// <summary>A sequence enclosed in ordinary parenthesis terminals.</summary>
    public static RulePattern Parens(params object[] terms)
    {
        System.ArgumentNullException.ThrowIfNull(terms);
        return new RulePattern(["(", .. terms, ")"]);
    }

    /// <summary>Alternatives consisting of individual whitespace-separated keywords.</summary>
    public static ChoiceRulePattern KeywordChoice(string keywords)
    {
        System.ArgumentNullException.ThrowIfNull(keywords);
        return new ChoiceRulePattern(keywords.Split((char[]?)null, System.StringSplitOptions.RemoveEmptyEntries));
    }

    public static RepetitionRulePattern Many(params object[] terms) => new(0, terms);

    public static RepetitionRulePattern OneOrMore(params object[] terms) => new(1, terms);

    /// <summary>A delimited list; minimumOccurrences is either zero or one.</summary>
    public static RepetitionRulePattern SeparatedBy(object delimiter, object item, int minimumOccurrences = 1)
    {
        System.ArgumentNullException.ThrowIfNull(delimiter);
        System.ArgumentNullException.ThrowIfNull(item);
        return new RepetitionRulePattern(minimumOccurrences, [item], delimiter);
    }
}
