using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlUpdateStatisticsGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            gb.Rule(UpdateStatisticsStatement)
                .CanBe("UPDATE", "STATISTICS", QualifiedName)
                .Or("UPDATE", "STATISTICS", QualifiedName, StrictIdentifierTerm)
                .Or("UPDATE", "STATISTICS", QualifiedName, "WITH", UpdateStatisticsOptionList)
                .Or("UPDATE", "STATISTICS", QualifiedName, StrictIdentifierTerm, "WITH", UpdateStatisticsOptionList);
            gb.Rule(UpdateStatisticsOptionList).Repeat(SeparatedBy(",", UpdateStatisticsOption));
            gb.Rule(UpdateStatisticsSimpleOption).OneOf("FULLSCAN", "NORECOMPUTE", "RESAMPLE");
            gb.Rule(UpdateStatisticsOnOffOptionName).OneOf("AUTO_DROP", "INCREMENTAL", "PERSIST_SAMPLE_PERCENT");
            gb.Rule(UpdateStatisticsOption).OneOf(
                UpdateStatisticsSimpleOption,
                Seq("SAMPLE", Expression, "PERCENT"),
                Seq("SAMPLE", Expression, "ROWS"),
                Seq("STATS_STREAM", "=", Expression),
                Seq("MAXDOP", "=", Expression),
                Seq(UpdateStatisticsOnOffOptionName, "=", IndexOnOffValue),
                Seq("ROWCOUNT", "=", Expression),
                Seq("PAGECOUNT", "=", Expression));
        }
    }
}
