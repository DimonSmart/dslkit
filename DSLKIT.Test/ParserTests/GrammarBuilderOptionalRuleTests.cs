using static DSLKIT.Terminals.GrammarPatterns;
using System;
using System.Linq;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;
using FluentAssertions;
using Xunit;

namespace DSLKIT.Test.ParserTests
{
    public class GrammarBuilderOptionalRuleTests
    {
        [Fact]
        public void Opt_WithSingleTerm_ShouldCreateExpectedProductions()
        {
            var grammarBuilder = new GrammarBuilder()
                .WithGrammarName("opt-single-term");

            var whereClause = grammarBuilder.Rule("WhereClause");
            var whereOpt = grammarBuilder.Rule("WhereOpt");

            grammarBuilder.Rule("Start").CanBe(whereOpt);
            grammarBuilder.Rule("WhereClause").CanBe("WHERE", "x", "=", "1");
            whereOpt.CanBe(Optional(whereClause));

            var grammar = grammarBuilder.BuildGrammar("Start");
            var whereOptProductions = grammar.Productions
                .Where(i => i.LeftNonTerminal.Name == "WhereOpt")
                .ToList();

            whereOptProductions.Should().HaveCount(2);
            whereOptProductions.Should().Contain(i =>
                i.ProductionDefinition.Count == 1 &&
                i.ProductionDefinition[0] is EmptyTerm);
            whereOptProductions.Should().Contain(i =>
                i.ProductionDefinition.Count == 1 &&
                i.ProductionDefinition[0].Name == "WhereClause");
        }

        [Fact]
        public void Opt_WithSequence_ShouldCreateExpectedProductions()
        {
            var grammarBuilder = new GrammarBuilder()
                .WithGrammarName("opt-sequence");

            var orderByClause = grammarBuilder.Rule("OrderByClause");
            var offsetFetchClause = grammarBuilder.Rule("OffsetFetchClause");
            var orderByAndOffsetOpt = grammarBuilder.Rule("OrderByAndOffsetOpt");

            grammarBuilder.Rule("Start").CanBe(orderByAndOffsetOpt);
            grammarBuilder.Rule("OrderByClause").CanBe("ORDER", "BY", "x");
            grammarBuilder.Rule("OffsetFetchClause").CanBe("OFFSET", "1", "ROWS");
            orderByAndOffsetOpt.CanBe(Optional(orderByClause, offsetFetchClause));

            var grammar = grammarBuilder.BuildGrammar("Start");
            var productions = grammar.Productions
                .Where(i => i.LeftNonTerminal.Name == "OrderByAndOffsetOpt")
                .ToList();

            productions.Should().HaveCount(2);
            productions.Should().Contain(i =>
                i.ProductionDefinition.Count == 1 &&
                i.ProductionDefinition[0] is EmptyTerm);
            productions.Should().Contain(i =>
                i.ProductionDefinition.Count == 2 &&
                i.ProductionDefinition[0].Name == "OrderByClause" &&
                i.ProductionDefinition[1].Name == "OffsetFetchClause");
        }

        [Fact]
        public void Opt_WithoutTerms_ShouldThrowArgumentException()
        {
            var grammarBuilder = new GrammarBuilder()
                .WithGrammarName("opt-invalid");

            var act = () => grammarBuilder.Rule("WhereOpt").CanBe(Optional());

            act.Should().Throw<ArgumentException>();
        }
    }
}
