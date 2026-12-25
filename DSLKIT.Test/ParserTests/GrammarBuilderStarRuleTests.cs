using static DSLKIT.Terminals.GrammarPatterns;
using System.Linq;
using DSLKIT.Lexer;
using DSLKIT.Parser;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;
using FluentAssertions;
using Xunit;

namespace DSLKIT.Test.ParserTests
{
    public class GrammarBuilderStarRuleTests
    {
        [Fact]
        public void Star_WithoutDelimiter_ShouldCreateExpectedProductions()
        {
            var grammarBuilder = new GrammarBuilder()
                .WithGrammarName("star-no-delimiter");

            var item = grammarBuilder.Rule("Item");
            var list = grammarBuilder.Rule("List");

            grammarBuilder.Rule("Start").CanBe(list);
            grammarBuilder.Rule("Item").CanBe("x");
            list.Repeat(Many(item));

            var grammar = grammarBuilder.BuildGrammar("Start");
            var listProductions = grammar.Productions
                .Where(i => i.LeftNonTerminal.Name == "List")
                .ToList();

            listProductions.Should().HaveCount(2);
            listProductions.Should().Contain(i =>
                i.ProductionDefinition.Count == 1 &&
                i.ProductionDefinition[0] is EmptyTerm);
            listProductions.Should().Contain(i =>
                i.ProductionDefinition.Count == 2 &&
                i.ProductionDefinition[0].Name == "List" &&
                i.ProductionDefinition[1].Name == "Item");
        }

        [Theory]
        [InlineData("", true)]
        [InlineData("x", true)]
        [InlineData("x,x", true)]
        [InlineData(",x", false)]
        [InlineData("x,", false)]
        [InlineData("x,,x", false)]
        public void Star_WithDelimiter_ShouldRequireItemsBetweenSeparators(string source, bool expected)
        {
            var gb = new GrammarBuilder();
            var item = gb.Rule("Item");
            var list = gb.Rule("List");
            item.CanBe("x");
            list.Repeat(SeparatedBy(",", item, 0));
            var grammar = gb.BuildGrammar("List");
            var settings = new LexerSettings();
            foreach (var terminal in grammar.Terminals)
                settings.Add(terminal);
            var tokens = new Lexer.Lexer(settings).GetTokens(new StringSourceStream(source));
            Assert.Equal(expected, new SyntaxParser(grammar).Parse(tokens).IsSuccess);
            Assert.Empty(grammar.ActionAndGotoTable.Conflicts);
        }
    }
}
