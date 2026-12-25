using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlUpdateStatisticsGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            gb.Rule(UpdateStatisticsStatement).CanBe(
                "UPDATE", "STATISTICS", QualifiedName,
                Choice(
                    Seq(),
                    StrictIdentifierTerm,
                    Seq("WITH", UpdateStatisticsOptionList),
                    Seq(StrictIdentifierTerm, "WITH", UpdateStatisticsOptionList)));
            gb.Rule(UpdateStatisticsOptionList).Repeat(SeparatedBy(",", UpdateStatisticsOption));
            gb.Rule(UpdateStatisticsSimpleOption).CanBe(Choice("FULLSCAN", "NORECOMPUTE", "RESAMPLE"));
            gb.Rule(UpdateStatisticsOnOffOptionName).CanBe(Choice("AUTO_DROP", "INCREMENTAL", "PERSIST_SAMPLE_PERCENT"));
            gb.Rule(UpdateStatisticsOption).OneOf(
                [UpdateStatisticsSimpleOption], ["SAMPLE", Expression, "PERCENT"], ["SAMPLE", Expression, "ROWS"],
                ["STATS_STREAM", "=", Expression], ["MAXDOP", "=", Expression],
                [UpdateStatisticsOnOffOptionName, "=", IndexOnOffValue], ["ROWCOUNT", "=", Expression],
                ["PAGECOUNT", "=", Expression]);
        }
    }
}
