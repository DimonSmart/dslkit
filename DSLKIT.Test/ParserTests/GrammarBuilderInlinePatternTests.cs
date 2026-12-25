using static DSLKIT.Terminals.GrammarPatterns;
using System;
using System.Linq;
using DSLKIT.Lexer;
using DSLKIT.Parser;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;
using FluentAssertions;
using Xunit;

namespace DSLKIT.Test.ParserTests
{
    public class GrammarBuilderInlinePatternTests
    {
        [Fact]
        public void Choice_InsideRule_ShouldExpandWithOptionalWithoutSyntheticNonTerminals()
        {
            var gb = new GrammarBuilder();
            gb.Rule("Start").CanBe(
                "SELECT",
                Choice("ALL", "DISTINCT"),
                Optional("FROM", "t"));

            var grammar = gb.BuildGrammar();
            var definitions = grammar.Productions
                .Select(production => string.Join(" ", production.ProductionDefinition.Select(term => term.Name)));

            definitions.Should().Equal(
                "SELECT ALL",
                "SELECT ALL FROM t",
                "SELECT DISTINCT",
                "SELECT DISTINCT FROM t");
            grammar.NonTerminals.Select(term => term.Name).Should().Equal("Start");
            grammar.Root.Name.Should().Be("Start");
        }

        [Fact]
        public void Choice_NestedInSequenceAndOneOf_ShouldExpandRecursively()
        {
            var gb = new GrammarBuilder();
            gb.Rule("Start").OneOf(["a", Choice("b", Seq("c", Optional("d")))], ["e"]);

            var definitions = gb.BuildGrammar().Productions
                .Select(production => string.Join(" ", production.ProductionDefinition.Select(term => term.Name)));

            definitions.Should().Equal("a b", "a c", "a c d", "e");
        }

        [Fact]
        public void Choice_ExpandedProductions_ShouldPreserveAstBinding()
        {
            var gb = new GrammarBuilder();
            gb.Rule("Start").CanBe("a", Choice("b", "c")).As(_ => throw new InvalidOperationException());

            var grammar = gb.BuildGrammar();
            grammar.Productions.Should().HaveCount(2);
            foreach (var production in grammar.Productions)
            {
                grammar.AstBindings.TryGet(production, out var binding).Should().BeTrue();
                binding.Should().NotBeNull();
            }
        }

        [Theory]
        [InlineData("begin end", true)]
        [InlineData("begin x y end", true)]
        [InlineData("begin x y x y end", true)]
        [InlineData("begin x end", false)]
        public void Many_ShouldRepeatWholeSequence(string input, bool expected)
        {
            var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
            gb.Rule("Start").CanBe("begin", Many("x", "y"), "end");

            var grammar = gb.BuildGrammar();
            grammar.Root.Name.Should().Be("Start");
            grammar.NonTerminals.Should().HaveCount(2);
            Parses(grammar, input).Should().Be(expected);
        }

        [Theory]
        [InlineData("red stop", true)]
        [InlineData("red blue red stop", true)]
        [InlineData("stop", false)]
        [InlineData("red blue", false)]
        public void OneOrMore_ShouldRepeatInlineAlternatives(string input, bool expected)
        {
            var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
            gb.Rule("Start").CanBe(OneOrMore(Choice("red", "blue")), "stop");

            var grammar = gb.BuildGrammar();
            grammar.Root.Name.Should().Be("Start");
            Parses(grammar, input).Should().Be(expected);
        }

        [Theory]
        [InlineData("items x y", true)]
        [InlineData("items x y , x y", true)]
        [InlineData("items", false)]
        [InlineData("items x y ,", false)]
        public void SeparatedBy_ShouldRequireItemsBetweenDelimiters(string input, bool expected)
        {
            var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
            gb.Rule("Start").CanBe("items", SeparatedBy(",", Seq("x", "y")));

            var grammar = gb.BuildGrammar();
            Parses(grammar, input).Should().Be(expected);
        }

        [Theory]
        [InlineData("list", true)]
        [InlineData("list x", true)]
        [InlineData("list x , x", true)]
        [InlineData("list , x", false)]
        public void SeparatedBy_WithinOptional_ShouldPermitEmptyList(string input, bool expected)
        {
            var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
            gb.Rule("Start").CanBe("list", Optional(SeparatedBy(",", "x")));

            var grammar = gb.BuildGrammar();
            Parses(grammar, input).Should().Be(expected);
        }

        [Theory]
        [InlineData("list", true)]
        [InlineData("list x", true)]
        [InlineData("list x , x", true)]
        [InlineData("list , x", false)]
        [InlineData("list x ,", false)]
        public void ZeroMinimumSeparatedBy_UsesTheSameListSemantics(string source, bool expected)
        {
            var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
            var root = gb.Rule("Root").CanBe("list", SeparatedBy(",", "x", minimumOccurrences: 0));
            Parses(gb.BuildGrammar(root), source).Should().Be(expected);
        }

        [Fact]
        public void KeywordChoice_PreservesWordOrderAndIndividualTerminals()
        {
            var gb = new GrammarBuilder().WithKeywordPolicy(wholeWord: true, ignoreCase: true);
            var root = gb.Rule("Root").CanBe(KeywordChoice("FIRST  SECOND\nTHIRD"));
            var grammar = gb.BuildGrammar(root);

            grammar.Productions.Select(p => p.ProductionDefinition.Single().Name)
                .Should().Equal("FIRST", "SECOND", "THIRD");
            Parses(grammar, "second").Should().BeTrue();
        }

        [Fact]
        public void KeywordChoice_RejectsEmptyLists()
        {
            Action empty = () => KeywordChoice("  \n ");
            empty.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void OneOf_AcceptsCollectionExpressionsAndEmptyAlternative()
        {
            var gb = new GrammarBuilder().AddTerminal(new SpaceTerminal());
            var root = gb.Rule("Root").OneOf([], ["a", "b"], ["c"]);
            var grammar = gb.BuildGrammar(root);

            grammar.Productions.Select(p => string.Join(" ", p.ProductionDefinition.Select(t => t.Name)))
                .Should().Equal("Empty", "a b", "c");
            Parses(grammar, "").Should().BeTrue();
            Parses(grammar, "a b").Should().BeTrue();
            Parses(grammar, "a").Should().BeFalse();
        }

        [Fact]
        public void Parens_ExpandsToOrdinaryTerminalsWithoutExtraRules()
        {
            var gb = new GrammarBuilder();
            var root = gb.Rule("Root").CanBe(Parens(Optional("x")));
            var grammar = gb.BuildGrammar(root);

            grammar.Productions.Select(p => string.Join(" ", p.ProductionDefinition.Select(t => t.Name)))
                .Should().Equal("( )", "( x )");
            grammar.NonTerminals.Should().ContainSingle();
            Parses(grammar, "()").Should().BeTrue();
            Parses(grammar, "(x)").Should().BeTrue();
        }

        [Fact]
        public void ReusingRepetitionPattern_ShouldReuseSingleGeneratedNonTerminal()
        {
            var gb = new GrammarBuilder();
            var items = Many("x");
            gb.Rule("Start").CanBe(items, "middle", items);

            var grammar = gb.BuildGrammar();
            grammar.NonTerminals.Should().HaveCount(2);
            grammar.Root.Name.Should().Be("Start");
            grammar.Productions.Should().HaveCount(3);
        }

        [Fact]
        public void Repetitions_ShouldRejectEmptyMatchingPatterns()
        {
            var gb = new GrammarBuilder();

            Action empty = () => Many();
            Action optional = () => OneOrMore(Optional("x"));
            Action emptyChoice = () => Many(Choice("x", Seq()));
            Action emptyDelimiter = () => SeparatedBy(Optional(","), "x");

            empty.Should().Throw<ArgumentException>();
            optional.Should().Throw<ArgumentException>();
            emptyChoice.Should().Throw<ArgumentException>();
            emptyDelimiter.Should().Throw<ArgumentException>();
        }

        private static bool Parses(Grammar grammar, string source)
        {
            var settings = new LexerSettings();
            foreach (var terminal in grammar.Terminals)
            {
                settings.Add(terminal);
            }

            var lexer = new Lexer.Lexer(settings);
            var tokens = lexer.GetTokens(new StringSourceStream(source))
                .Where(token => token.Terminal.Flags != TermFlags.Space)
                .ToList();

            return new SyntaxParser(grammar).Parse(tokens).IsSuccess;
        }
    }
}
