using DSLKIT.Formatting;
using DSLKIT.Parser;
using DSLKIT.Terminals;
using DSLKIT.Tokens;
using System.Linq;
using Xunit;

namespace DSLKIT.Test.ParserTests;

public sealed class ContextualKeywordTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void KeywordFallback_IsOptInAndPreservesOriginalToken(bool enabled)
    {
        var builder = new GrammarBuilder().WithKeywordPolicy(wholeWord: true, ignoreCase: true);
        var identifier = new IdentifierTerminal();
        builder.Rule("Start").CanBe("SELECT", identifier);
        builder.Rule("Start").CanBe("ORDER", "PATH");
        builder.Rule("Start").CanBe("ORDER", "BY");
        if (enabled)
            builder.WithContextualKeywords(identifier, ["PATH"]);
        var grammar = builder.BuildGrammar();
        var path = grammar.Terminals.OfType<KeywordTerminal>().Single(t => t.Name == "PATH");
        var by = grammar.Terminals.OfType<KeywordTerminal>().Single(t => t.Name == "BY");
        var select = grammar.Terminals.OfType<KeywordTerminal>().Single(t => t.Name == "SELECT");
        var order = grammar.Terminals.OfType<KeywordTerminal>().Single(t => t.Name == "ORDER");
        var trivia = new FormattingTrivia([new StringToken(6, 1, " ", " ", new SpaceTerminal())], []);
        var token = new StringToken(7, 4, "PaTh", "PaTh", path, trivia);

        var parser = new SyntaxParser(grammar);
        var result = parser.Parse([new StringToken(0, 6, "SELECT", "SELECT", select), token]);
        Assert.Equal(enabled, result.IsSuccess);
        if (enabled)
        {
            var terminalNode = Assert.IsType<TerminalNode>(result.ParseTree!.Children.Last());
            Assert.Same(identifier, terminalNode.Token.Terminal);
            Assert.Equal(token.OriginalString, terminalNode.Token.OriginalString);
            Assert.Equal(token.Position, terminalNode.Token.Position);
            Assert.Equal(token.Length, terminalNode.Token.Length);
            Assert.Equal(token.Trivia, terminalNode.Token.Trivia);
        }

        // Direct keyword shifts take precedence; reserved BY is never reinterpreted.
        var direct = parser.Parse([new StringToken(0, 5, "ORDER", "ORDER", order), token]);
        Assert.True(direct.IsSuccess);
        Assert.Same(path, Assert.IsType<TerminalNode>(direct.ParseTree!.Children.Last()).Token.Terminal);
        Assert.False(parser.Parse([new StringToken(0, 6, "SELECT", "SELECT", select),
            new StringToken(7, 2, "BY", "BY", by)]).IsSuccess);
    }
}
