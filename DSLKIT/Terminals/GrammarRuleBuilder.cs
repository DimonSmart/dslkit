using System;
using System.Collections.Generic;
using DSLKIT.Ast;
using DSLKIT.NonTerminals;
using DSLKIT.Parser;

namespace DSLKIT.Terminals;

/// <summary>A named grammar rule that can also appear on the right-hand side of another rule.</summary>
public sealed class GrammarRuleBuilder : INonTerminal
{
    private readonly GrammarBuilder _grammarBuilder;
    private IReadOnlyList<Production> _lastAlternatives = [];

    internal GrammarRuleBuilder(GrammarBuilder grammarBuilder, INonTerminal symbol)
    {
        _grammarBuilder = grammarBuilder;
        Symbol = symbol;
    }

    internal INonTerminal Symbol { get; }
    public string Name => Symbol.Name;
    public string DictionaryKey => Symbol.DictionaryKey;

    public GrammarRuleBuilder CanBe(params object[] terms)
    {
        _lastAlternatives = _grammarBuilder.Define(Symbol, terms);
        return this;
    }

    public GrammarRuleBuilder Or(params object[] terms) => CanBe(terms);

    public GrammarRuleBuilder OneOf(params object[][] alternatives)
    {
        ArgumentNullException.ThrowIfNull(alternatives);
        if (alternatives.Length == 0 || Array.Exists(alternatives, alternative => alternative == null))
            throw new ArgumentException("At least one non-null alternative is required.", nameof(alternatives));

        var productions = new List<Production>();
        foreach (var alternative in alternatives)
            productions.AddRange(_grammarBuilder.Define(Symbol, alternative));
        _lastAlternatives = productions;
        return this;
    }

    /// <summary>Defines a named list, preserving the rule name in the parse tree.</summary>
    public GrammarRuleBuilder Repeat(RepetitionRulePattern pattern)
    {
        _lastAlternatives = _grammarBuilder.DefineRepetition(Symbol, pattern);
        return this;
    }

    /// <summary>Defines a named list and binds its single-symbol items to a flat typed AST list.</summary>
    public GrammarRuleBuilder Repeat<TItem>(RepetitionRulePattern pattern) where TItem : class, IAstNode
    {
        ArgumentNullException.ThrowIfNull(pattern);
        if (pattern.Terms.Length != 1 || pattern.Terms[0] is not (INonTerminal or ITerminal or string or Enum))
            throw new ArgumentException("A typed AST list requires one item rule or terminal.", nameof(pattern));

        _lastAlternatives = _grammarBuilder.DefineRepetition(Symbol, pattern,
            (production, kind) => _grammarBuilder.BindAst(production,
                new AstNodeBinding(context => AstListNode<TItem>.FromRepetition(context, kind))));
        return this;
    }

    /// <summary>Sets the default AST binding for all alternatives of this rule.</summary>
    public GrammarRuleBuilder Ast<TAst>() where TAst : IAstNode
    {
        _grammarBuilder.BindAst(Symbol, new AstNodeBinding(typeof(TAst)));
        return this;
    }

    public GrammarRuleBuilder Ast(Func<AstBuildContext, IAstNode> factory)
    {
        _grammarBuilder.BindAst(Symbol, new AstNodeBinding(factory));
        return this;
    }

    /// <summary>Sets the AST binding only on the alternatives defined by the previous CanBe, Or or OneOf.</summary>
    public GrammarRuleBuilder As<TAst>() where TAst : IAstNode => BindAlternatives(new AstNodeBinding(typeof(TAst)));

    public GrammarRuleBuilder As(Func<AstBuildContext, IAstNode> factory) => BindAlternatives(new AstNodeBinding(factory));

    private GrammarRuleBuilder BindAlternatives(AstNodeBinding binding)
    {
        if (_lastAlternatives.Count == 0)
            throw new InvalidOperationException("Define an alternative before assigning its AST binding.");

        foreach (var production in _lastAlternatives)
            _grammarBuilder.BindAst(production, binding);
        return this;
    }

    public override string ToString() => Name;
}

internal enum RepetitionProductionKind { Empty, Single, Append, Forward }
