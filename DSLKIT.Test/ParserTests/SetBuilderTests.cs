using System.IO;
using DSLKIT.Terminals;
using DSLKIT.Visualizers;
using Xunit;
using DSLKIT.Test.Common;

namespace DSLKIT.Test.ParserTests
{
    public class ItemSetsBuilderTests : GrammarTestsBase
    {
        public ItemSetsBuilderTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {
        }

        [Theory]
        // https://web.cs.dal.ca/~sjackson/lalr1.html
        [InlineData("sjackson", "S → N;N → V = E;N → E;E → V;V → x;V → * E", "S")]
        // https://www.cs.colostate.edu/~mstrout/CS453Spring11/Slides/19-LR-table-build.ppt.pdf
        [InlineData("mstrout", "S' → S e;S → ( S );S → i", "S'")]
        // https://www.javatpoint.com/lalr-1-parsing
        [InlineData("javatpoint", "S' → S; S → A A;A → a A;A → b", "S'")]
        // https://web.cs.dal.ca/~sjackson/lalr1.html with epsilon
        [InlineData("sjackson_with_ε", "S → N;N → V = E;N → E;E → V;V → x;V → * E;V → ε", "S")]
        public void SetBuilderTest(string grammarName, string grammarDefinition, string rootName)
        {
            var grammar = new GrammarBuilder()
                .WithGrammarName(grammarName)
                .AddProductionsFromString(grammarDefinition)
                .WithOnRuleSetCreated(ruleSets =>
                {
                    File.WriteAllText($"{grammarName}_RuleSets.txt",
                        RuleSetsVisualizer.Visualize(ruleSets));
                })
                .WithOnTranslationTableCreated(translationTable =>
                {
                    File.WriteAllText($"{grammarName}_TranslationTable.txt",
                        TranslationTableVisualizer.Visualize(translationTable));
                })
                .WithOnExtendedGrammarCreated(exProductions =>
                {
                    File.WriteAllText($"{grammarName}_ExtendedGrammar.txt",
                        ExtendedGrammarVisualizer.Visualize(exProductions));
                })
                .WithOnFirstsCreated(firsts =>
                {
                    File.WriteAllText($"{grammarName}_Firsts.txt",
                        FirstsVisualizer.Visualize(firsts));
                })
                .WithOnReductionStep0(rule2FollowSet =>
                    {
                        File.WriteAllText($"{grammarName}_ReductionStep0.txt",
                            Rule2FollowSetVisualizer.Visualize(rule2FollowSet));
                    }
                )
                .WithOnReductionStep1(mergedRows =>
                {
                    File.WriteAllText($"{grammarName}_ReductionStep1.txt",
                        MergedRowsVisualizer.Visualize(mergedRows));
                })
                .BuildGrammar(rootName);

            ShowGrammar(grammar);
            File.WriteAllText($"{grammarName}_Follow.txt", FollowVisualizer.Visualize(grammar.Follows));
            File.WriteAllText($"{grammarName}_RuleSetsInGraphvizFormat.dot",
                RuleSetsDotExporter.Visualize(grammar.RuleSets));
            File.WriteAllText($"{grammarName}_ActionAndGotoTable.txt",
                ActionAndGotoTableVisualizer.Visualize(grammar.ActionAndGotoTable));
        }
    }
}
