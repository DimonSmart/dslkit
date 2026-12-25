using System;
using System.Linq;
using DSLKIT.Terminals;
using DSLKIT.Test.Common;
using FluentAssertions;
using Xunit;

namespace DSLKIT.Test.ParserTests
{
    public class FollowCalculatorTests : GrammarTestsBase
    {
        public FollowCalculatorTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
        }

        [Theory]
        // http://user.it.uu.se/~kostis/Teaching/KT1-12/Slides/lecture06.pdf
        [InlineData(
            "kostis", "E",
            "E → T X; T → ( E ); T → int Y; X → + E; X → ε; Y → * T; Y → ε",
            "E → ) Eof;T → ) + Eof;X → ) Eof;Y → ) + Eof")]

        // https://www.jambe.co.nz/UNI/FirstAndFollowSets.html
        [InlineData(
            "jambe", "E",
            "E → T E'; E' → + T E'; E' → ε; T → F T';T' → * F T'; T' → ε; F → ( E ); F → id",
            "E → ) Eof;E' → ) Eof;F → ) * + Eof;T → ) + Eof;T' → ) + Eof")]
        [InlineData("sjackson", "S", "S → N;N → V = E;N → E;E → V;V → x;V → * E;",
            "E → = Eof;N → Eof;S → Eof;V → = Eof")]
        [InlineData("slystudy", "S1",
            "S1 → S; S → A C d; S → C b a b; S → B a; S → d; A → c; A → C B; B → S d; B → ε; C → e; C → ε;",
            "A → d e;B → a d e;C → a b c d e;S → Eof d;S1 → Eof")]

        // Additional test cases to verify the fix for back-cycle epsilon checking
        [InlineData("epsilon_test1", "S",
            "S → A B C; A → a; A → ε; B → b; B → ε; C → c",
            "A → b c;B → c;C → Eof;S → Eof")]
        [InlineData("epsilon_test2", "S",
            "S → A B; A → C D; B → b; C → c; C → ε; D → d; D → ε",
            "A → b;B → Eof;C → b d;D → b;S → Eof")]
        public void FollowSetCreation_Test(string grammarName, string rootProductionName, string grammarDefinition,
            string expectedFollows)
        {
            var grammar = new GrammarBuilder()
                .WithGrammarName(grammarName)
                .AddProductionsFromString(grammarDefinition)
                .WithOnFollowsCreated(follows =>
                {
                    var actual = follows
                        .Where(pair => pair.Key.NonTerminal.Name != "__dslkit_start")
                        .GroupBy(pair => pair.Key.NonTerminal.Name)
                        .OrderBy(group => group.Key, StringComparer.Ordinal)
                        .Select(group => group.Key + " → " + string.Join(" ",
                            group.SelectMany(pair => pair.Value).Select(term => term.Name)
                                .Distinct().OrderBy(name => name, StringComparer.Ordinal)));

                    string.Join(";", actual).Should().Be(expectedFollows);
                })
                .BuildGrammar(rootProductionName);
            ShowGrammar(grammar);
        }
    }
}
