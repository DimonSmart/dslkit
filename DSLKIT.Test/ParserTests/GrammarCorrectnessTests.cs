using static DSLKIT.Terminals.GrammarPatterns;
using System.Linq;
using DSLKIT.Lexer;
using DSLKIT.NonTerminals;
using DSLKIT.Parser;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;
using Xunit;

namespace DSLKIT.Test.ParserTests;

public class GrammarCorrectnessTests
{
    [Theory]
    [InlineData("a c")]
    [InlineData("a b c")]
    [InlineData("a b d c")]
    [InlineData("a d c")]
    public void FollowIncludesEntireNullableSuffix(string source)
    {
        var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
        var a = gb.Rule("A");
        var b = gb.Rule("B");
        var d = gb.Rule("D");
        gb.Rule("Start").CanBe(a, b, d, "c");
        a.CanBe("a");
        b.CanBe(Optional("b"));
        d.CanBe(Optional("d"));
        Assert.True(Parses(gb.BuildGrammar(), source));
    }

    [Fact]
    public void FirstDoesNotContainEpsilonWhenOnlyPrefixIsNullable()
    {
        var gb = new GrammarBuilder();
        var prefix = gb.Rule("Prefix");
        var item = gb.Rule("Item");
        gb.Rule("Start").CanBe(item);
        item.CanBe(prefix, "end");
        prefix.CanBe(Optional("x"));

        var firsts = gb.BuildGrammar().Firsts
            .Where(pair => pair.Key.NonTerminal.Name == "Item")
            .SelectMany(pair => pair.Value).ToList();

        Assert.Contains(firsts, term => term.Name == "x");
        Assert.Contains(firsts, term => term.Name == "end");
        Assert.DoesNotContain(firsts, term => term is EmptyTerm);
    }

    [Fact]
    public void EmptySequenceDefinesEpsilon()
    {
        var gb = new GrammarBuilder();
        var item = gb.Rule("Item");
        gb.Rule("Start").CanBe(item, "end");
        item.CanBe();
        Assert.True(Parses(gb.BuildGrammar(), "end"));
    }

    [Fact]
    public void BuildingAgainDoesNotChangeEarlierGrammar()
    {
        var gb = new GrammarBuilder();
        gb.Rule("Start").CanBe("x");
        var first = gb.BuildGrammar();
        gb.Rule("Start").CanBe("y");
        var second = gb.BuildGrammar();

        Assert.Single(first.Productions);
        Assert.Single(first.Terminals);
        Assert.Equal(2, second.Productions.Count);
        Assert.True(Parses(first, "x"));
        Assert.True(Parses(second, "y"));
    }

    [Theory]
    [InlineData("x")]
    [InlineData("x+x")]
    [InlineData("x+x+x")]
    public void RecursiveRootIsReducedNormally(string source)
    {
        var gb = new GrammarBuilder();
        var expr = gb.Rule("Expr");
        expr.CanBe(expr, "+", "x");
        expr.CanBe("x");
        var grammar = gb.BuildGrammar("Expr");
        var result = Parse(grammar, source);
        Assert.True(result.IsSuccess);
        Assert.Equal("Expr", result.ParseTree.Term.Name);
        Assert.Equal(2, grammar.Productions.Count);
        Assert.Single(grammar.NonTerminals);
    }

    [Fact]
    public void EmptyRootIsAccepted()
    {
        var gb = new GrammarBuilder();
        gb.Rule("Root").CanBe();
        var result = Parse(gb.BuildGrammar(), "");
        Assert.True(result.IsSuccess);
        Assert.Equal("Root", result.ParseTree.Term.Name);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RepetitionRejectsIndirectlyNullableItem(bool named)
    {
        var gb = new GrammarBuilder();
        var item = gb.Rule("Item");
        var inner = gb.Rule("Inner");
        var list = gb.Rule("List");
        if (named)
            list.Repeat(Many(item));
        else
            list.CanBe(Many(item));
        item.CanBe(inner);
        inner.CanBe(Optional("x"));
        Assert.Throws<System.InvalidOperationException>(() => gb.BuildGrammar("List"));
    }

    [Fact]
    public void RepetitionRejectsNullableSeparator()
    {
        var gb = new GrammarBuilder();
        var separator = gb.Rule("Separator");
        gb.Rule("List").CanBe(SeparatedBy(separator, "x"));
        separator.CanBe(Optional(","));
        Assert.Throws<System.InvalidOperationException>(() => gb.BuildGrammar("List"));
    }

    [Fact]
    public void SharedSymbolsDoNotShareGrammarDefinitions()
    {
        var root = new NonTerminal("Root");
        var first = new GrammarBuilder();
        var second = new GrammarBuilder();
        first.Rule(root).CanBe("x");
        second.Rule(root).CanBe("y");

        Assert.True(Parses(first.BuildGrammar(root), "x"));
        Assert.True(Parses(second.BuildGrammar(root), "y"));
        Assert.Single(first.BuildGrammar(root).Productions);
        Assert.Single(second.BuildGrammar(root).Productions);
    }

    [Fact]
    public void StrictModeRejectsUnresolvedShiftReduceConflicts()
    {
        var gb = new GrammarBuilder().WithStrictConflicts();
        var expr = gb.Rule("Expr");
        expr.CanBe(expr, "+", expr).Or("x");

        var exception = Assert.Throws<GrammarConflictException>(() => gb.BuildGrammar(expr));
        Assert.Contains(exception.Conflicts, conflict =>
            conflict.Kind == ParserConflictKind.ShiftReduce && conflict.TerminalName == "+");
        Assert.All(exception.Conflicts, conflict => Assert.Null(conflict.Resolution));

        gb.Precedence(Assoc.Left, "+");
        var grammar = gb.BuildGrammar(expr);
        Assert.True(Parses(grammar, "x+x+x"));
        Assert.All(grammar.ActionAndGotoTable.Conflicts, conflict => Assert.NotNull(conflict.Resolution));
    }

    [Fact]
    public void StrictModeRejectsReduceReduceConflicts()
    {
        var gb = new GrammarBuilder().WithStrictConflicts();
        var root = gb.Rule("Root");
        var a = gb.Rule("A");
        var b = gb.Rule("B");
        root.CanBe(Choice(a, b));
        a.CanBe("x");
        b.CanBe("x");

        var exception = Assert.Throws<GrammarConflictException>(() => gb.BuildGrammar(root));
        Assert.Contains(exception.Conflicts, conflict => conflict.Kind == ParserConflictKind.ReduceReduce);
    }

    [Fact]
    public void CustomEofIsUsedForAccept()
    {
        var gb = new GrammarBuilder().WithEof(new CustomEof());
        var root = gb.Rule("Root").CanBe("x");
        Assert.True(Parses(gb.BuildGrammar(root), "x"));
    }

    private sealed class CustomEof : IEofTerminal
    {
        public string Name => "CustomEof";
        public TermFlags Flags => TermFlags.None;
        public TerminalPriority Priority => TerminalPriority.High;
        public bool CanStartWith(char c) => false;

        public bool TryMatch(ISourceStream source, out DSLKIT.Tokens.IToken token)
        {
            token = null;
            return false;
        }
    }

    private enum RuleName { Root, Item, Separator }
    private enum OtherRule { Root }
    private enum AliasedRule { Root, Alias = Root }

    [Fact]
    public void EnumSymbolsResolveToTheSameNamedRules()
    {
        var gb = new GrammarBuilder();
        gb.Rule(RuleName.Root).CanBe(RuleName.Item, Optional("!"));
        gb.Rule(RuleName.Item).CanBe("x");

        var grammar = gb.BuildGrammar(RuleName.Root);

        Assert.Equal("Root", grammar.Root.Name);
        Assert.True(Parses(grammar, "x!"));
        Assert.Equal(2, grammar.NonTerminals.Count);
    }

    [Fact]
    public void EnumCatalogRejectsInvalidOrMixedSymbols()
    {
        var gb = new GrammarBuilder();
        gb.Rule(RuleName.Root).CanBe("x");
        Assert.Throws<System.ArgumentException>(() => gb.Rule((RuleName)999));
        Assert.Throws<System.ArgumentException>(() => gb.Rule(OtherRule.Root));
        Assert.Throws<System.ArgumentException>(() => new GrammarBuilder().Rule(AliasedRule.Root));
    }

    [Fact]
    public void EnumSymbolsCannotBypassNullableRepetitionValidation()
    {
        var gb = new GrammarBuilder();
        gb.Rule(RuleName.Root).Repeat(SeparatedBy(RuleName.Separator, RuleName.Item));
        gb.Rule(RuleName.Item).CanBe("x");
        gb.Rule(RuleName.Separator).CanBe(Optional(","));

        Assert.Throws<System.InvalidOperationException>(() => gb.BuildGrammar(RuleName.Root));
    }

    private static bool Parses(Grammar grammar, string source) => Parse(grammar, source).IsSuccess;

    private static ParseResult Parse(Grammar grammar, string source)
    {
        var settings = new LexerSettings();
        foreach (var terminal in grammar.Terminals)
            settings.Add(terminal);
        var tokens = new Lexer.Lexer(settings).GetTokens(new StringSourceStream(source))
            .Where(token => token.Terminal.Flags != TermFlags.Space).ToList();
        return new SyntaxParser(grammar).Parse(tokens);
    }
}
