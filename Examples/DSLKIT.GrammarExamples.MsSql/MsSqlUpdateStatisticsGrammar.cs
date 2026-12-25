using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlUpdateStatisticsGrammar
    {
        public static void Build(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var updateStatisticsStatement = gb.Rule("UpdateStatisticsStatement");
            var updateStatisticsOptionList = gb.Rule("UpdateStatisticsOptionList");
            var updateStatisticsSimpleOption = gb.Rule("UpdateStatisticsSimpleOption");
            var updateStatisticsOnOffOptionName = gb.Rule("UpdateStatisticsOnOffOptionName");
            var updateStatisticsOption = gb.Rule("UpdateStatisticsOption");
            var expression = gb.Rule("Expression");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var qualifiedName = gb.Rule("QualifiedName");
            var indexOnOffValue = gb.Rule("IndexOnOffValue");

            updateStatisticsStatement
                .CanBe("UPDATE", "STATISTICS", qualifiedName)
                .Or("UPDATE", "STATISTICS", qualifiedName, strictIdentifierTerm)
                .Or("UPDATE", "STATISTICS", qualifiedName, "WITH", updateStatisticsOptionList)
                .Or("UPDATE", "STATISTICS", qualifiedName, strictIdentifierTerm, "WITH", updateStatisticsOptionList);
            updateStatisticsOptionList.Repeat(SeparatedBy(",", updateStatisticsOption));
            updateStatisticsSimpleOption.OneOf("FULLSCAN", "NORECOMPUTE", "RESAMPLE");
            updateStatisticsOnOffOptionName.OneOf("AUTO_DROP", "INCREMENTAL", "PERSIST_SAMPLE_PERCENT");
            updateStatisticsOption.OneOf(
                updateStatisticsSimpleOption,
                Seq("SAMPLE", expression, "PERCENT"),
                Seq("SAMPLE", expression, "ROWS"),
                Seq("STATS_STREAM", "=", expression),
                Seq("MAXDOP", "=", expression),
                Seq(updateStatisticsOnOffOptionName, "=", indexOnOffValue),
                Seq("ROWCOUNT", "=", expression),
                Seq("PAGECOUNT", "=", expression));
        }
    }
}
