using System.Linq;
using DSLKIT.Lexer;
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
        var a = gb.NT("A");
        var b = gb.NT("B");
        var d = gb.NT("D");
        gb.Prod("Start").Is(a, b, d, "c");
        gb.Prod(a).Is("a");
        gb.Opt(b, "b");
        gb.Opt(d, "d");
        Assert.True(Parses(gb.BuildGrammar(), source));
    }

    [Fact]
    public void FirstDoesNotContainEpsilonWhenOnlyPrefixIsNullable()
    {
        var gb = new GrammarBuilder();
        var prefix = gb.NT("Prefix");
        var item = gb.NT("Item");
        gb.Prod("Start").Is(item);
        gb.Prod(item).Is(prefix, "end");
        gb.Opt(prefix, "x");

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
        var item = gb.NT("Item");
        gb.Prod("Start").Is(item, "end");
        gb.Prod(item).Is();
        Assert.True(Parses(gb.BuildGrammar(), "end"));
    }

    [Fact]
    public void BuildingAgainDoesNotChangeEarlierGrammar()
    {
        var gb = new GrammarBuilder();
        gb.Prod("Start").Is("x");
        var first = gb.BuildGrammar();
        gb.Prod("Start").Is("y");
        var second = gb.BuildGrammar();

        Assert.Single(first.Productions);
        Assert.Single(first.Terminals);
        Assert.Equal(2, second.Productions.Count);
        Assert.True(Parses(first, "x"));
        Assert.True(Parses(second, "y"));
    }

    private static bool Parses(Grammar grammar, string source)
    {
        var settings = new LexerSettings();
        foreach (var terminal in grammar.Terminals)
            settings.Add(terminal);
        var tokens = new Lexer.Lexer(settings).GetTokens(new StringSourceStream(source))
            .Where(token => token.Terminal.Flags != TermFlags.Space).ToList();
        return new SyntaxParser(grammar).Parse(tokens).IsSuccess;
    }
}
