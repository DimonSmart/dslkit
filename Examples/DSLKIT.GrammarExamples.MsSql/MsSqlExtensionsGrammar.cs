using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;
using DSLKIT.Terminals;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlExtensionsGrammar
    {
        public static void BuildTriggerGrammar(GrammarBuilder gb)
        {
            gb.Rule(CreateTriggerHead).CanBe("CREATE", Optional("OR", "ALTER"), "TRIGGER");
            gb.Rule(CreateTriggerHead).CanBe("ALTER", "TRIGGER");

            gb.Rule(CreateTriggerFireClause).CanBe(Choice("FOR", "AFTER"), CreateTriggerEventList);
            gb.Rule(CreateTriggerFireClause).CanBe("INSTEAD", "OF", CreateTriggerEventList);

            gb.Rule(CreateTriggerEventList).Repeat(SeparatedBy(",", CreateTriggerEvent));
            gb.Rule(CreateTriggerEvent)
                .CanBe(StrictIdentifierTerm)
                .CanBe(Choice("INSERT", "UPDATE", "DELETE"));

            gb.Rule(CreateTriggerWithOptionList).Repeat(SeparatedBy(",", CreateTriggerWithOption));
            gb.Rule(CreateTriggerWithOption)
                .CanBe(CreateProcExecuteAsClause)
                .CanBe(Choice("ENCRYPTION", "SCHEMABINDING", "NATIVE_COMPILATION"));

            gb.Rule(CreateTriggerStatement).CanBe(
                CreateTriggerHead, QualifiedName, "ON", QualifiedName, Optional("WITH", CreateTriggerWithOptionList),
                CreateTriggerFireClause, "AS", CreateProcBodyBlock);
            gb.Rule(CreateTriggerStatement).CanBe(
                CreateTriggerHead, QualifiedName, "ON", QualifiedName, Optional("WITH", CreateTriggerWithOptionList),
                CreateTriggerFireClause, "NOT", "FOR", "REPLICATION", "AS", CreateProcBodyBlock);
            gb.Rule(CreateTriggerStatement).CanBe(CreateTriggerHead, QualifiedName, "ON", "ALL", "SERVER", CreateTriggerFireClause, "AS", CreateProcBodyBlock);
            gb.Rule(CreateTriggerStatement).CanBe(CreateTriggerHead, QualifiedName, "ON", "DATABASE", CreateTriggerFireClause, "AS", CreateProcBodyBlock);
            gb.Rule(CreateTriggerStatement).CanBe(CreateTriggerHead, QualifiedName, "ON", "ALL", "SERVER", "WITH", CreateTriggerWithOptionList, CreateTriggerFireClause, "AS", CreateProcBodyBlock);
            gb.Rule(CreateTriggerStatement).CanBe(CreateTriggerHead, QualifiedName, "ON", "DATABASE", "WITH", CreateTriggerWithOptionList, CreateTriggerFireClause, "AS", CreateProcBodyBlock);

            gb.Rule(DropTriggerStatement).CanBe("DROP", "TRIGGER", Optional(DropIfExistsClause), QualifiedName);
            gb.Rule(DropTriggerStatement).CanBe("DROP", "TRIGGER", Optional(DropIfExistsClause), QualifiedName, "ON", "DATABASE");
        }

        public static void BuildGraphGrammar(GrammarBuilder gb, ITerminal number)
        {
            gb.Rule(GraphIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .CanBe(Choice("NAME", "SOURCE", "TARGET"));
            gb.Rule(MatchGraphPattern).CanBe(MatchGraphPath);
            gb.Rule(MatchGraphPattern).CanBe("SHORTEST_PATH", Parens(MatchGraphShortestPath));
            gb.Rule(MatchGraphPattern).CanBe(MatchGraphPattern, "AND", MatchGraphPath);
            gb.Rule(MatchGraphPattern).CanBe(MatchGraphPattern, "AND", "SHORTEST_PATH", Parens(MatchGraphShortestPath));
            gb.Rule(MatchGraphShortestPath).CanBe(MatchGraphShortestPathBody, Optional("+"));
            gb.Rule(MatchGraphShortestPath).CanBe(MatchGraphShortestPathBody, "{", number, ",", number, "}");
            gb.Rule(MatchGraphPath).CanBe(GraphIdentifierTerm, Optional(MatchGraphStepChain));
            gb.Rule(MatchGraphShortestPathBody).CanBe(GraphIdentifierTerm, Parens(MatchGraphStepChain));
            gb.Rule(MatchGraphStep)
                .CanBe("-", Parens(GraphIdentifierTerm), "-", ">", GraphIdentifierTerm)
                .Or("<", "-", Parens(GraphIdentifierTerm), "-", GraphIdentifierTerm)
                .Or("-", Parens(GraphIdentifierTerm), "-", GraphIdentifierTerm);
            gb.Rule(MatchGraphStepChain).Repeat(OneOrMore(MatchGraphStep));
        }

        public static void BuildMergeGrammar(GrammarBuilder gb)
        {
            gb.Rule(MergeAliasTerm)
                .CanBe(StrictIdentifierTerm)
                .CanBe(Choice("NAME", "SOURCE", "TARGET"));
            gb.Rule(MergeTargetTable).OneOf(
                [QualifiedName, Optional("AS", MergeAliasTerm)], [QualifiedName, MergeAliasTerm],
                [QualifiedName, "WITH", Parens(TableHintLimitedList), Optional("AS", MergeAliasTerm)],
                [QualifiedName, "WITH", Parens(TableHintLimitedList), MergeAliasTerm]);
            gb.Rule(MergeSourceTable).CanBe(TableSource);
            gb.Rule(MergeOutputClauseOpt).CanBe(Optional(DeleteOutputClause));
            gb.Rule(MergeOptionClauseOpt).CanBe(Optional(OptionClause));
            gb.Rule(MergeStatement).CanBe(
                "MERGE",
                Choice(
                    Seq(),
                    "INTO",
                    Seq("TOP", TopValue, Optional("PERCENT")),
                    Seq("TOP", TopValue, Optional("PERCENT"), "INTO")),
                MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList,
                MergeOutputClauseOpt, MergeOptionClauseOpt);
            gb.Rule(MergeWhenList).Repeat(OneOrMore(MergeWhen));
            gb.Rule(MergeWhen).OneOf(
                ["WHEN", "MATCHED", Optional("AND", SearchCondition), "THEN", MergeMatchedAction],
                ["WHEN", "NOT", "MATCHED", Optional("BY", "TARGET"), Optional("AND", SearchCondition), "THEN", MergeNotMatchedAction],
                ["WHEN", "NOT", "MATCHED", "BY", "SOURCE", Optional("AND", SearchCondition), "THEN", MergeMatchedAction]);
            gb.Rule(MergeMatchedAction).OneOf(["UPDATE", "SET", UpdateSetList], ["DELETE"]);
            gb.Rule(MergeNotMatchedAction).OneOf(
                ["INSERT", Parens(InsertColumnList), "VALUES", Parens(InsertValueList)],
                ["INSERT", "VALUES", Parens(InsertValueList)],
                ["INSERT", Parens(InsertColumnList), "DEFAULT", "VALUES"], ["INSERT", "DEFAULT", "VALUES"]);
        }

        public static void BuildSecurityPolicyGrammar(GrammarBuilder gb)
        {
            gb.Rule(CreateSecurityPolicyStatement).CanBe(
                "CREATE", "SECURITY", "POLICY", QualifiedName, SecurityPolicyClauseList,
                Optional("WITH", Parens(SecurityPolicyOptionList)));
            gb.Rule(AlterSecurityPolicyStatement).CanBe(
                "ALTER", "SECURITY", "POLICY", QualifiedName, SecurityPolicyClauseList,
                Optional("WITH", Parens(SecurityPolicyOptionList)));
            gb.Rule(SecurityPolicyClauseList).Repeat(SeparatedBy(",", SecurityPolicyClause));
            gb.Rule(SecurityPolicyClause).CanBe(
                Choice(
                    Seq("ADD", Choice("FILTER", "BLOCK"), "PREDICATE", FunctionCall),
                    Seq("DROP", Choice("FILTER", "BLOCK"), "PREDICATE")),
                "ON", QualifiedName);
            gb.Rule(SecurityPolicyOptionName).CanBe(Choice("STATE", "SCHEMABINDING"));
            gb.Rule(SecurityPolicyOptionList).Repeat(SeparatedBy(",", SecurityPolicyOption));
            gb.Rule(SecurityPolicyOption).CanBe(SecurityPolicyOptionName, "=", Choice("ON", "OFF"));
        }

        public static void BuildExternalObjectGrammar(GrammarBuilder gb)
        {
            gb.Rule(ExternalObjectIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .CanBe("NAME");
            gb.Rule(ExternalObjectQualifiedName).Repeat(SeparatedBy(".", ExternalObjectIdentifierTerm));
            gb.Rule(ExternalObjectQualifiedName).CanBe(ExternalObjectQualifiedName, ".", ".", ExternalObjectIdentifierTerm);
            gb.Rule(CreateExternalTableStatement).CanBe(
                "CREATE", "EXTERNAL", "TABLE", QualifiedName,
                Parens(CreateTableElementList, Optional(")", "WITH", "(", ExternalTableOptionList)));
            gb.Rule(ExternalTableOptionList).Repeat(SeparatedBy(",", Seq(
                KeywordChoice("""
                    LOCATION DATA_SOURCE FILE_FORMAT REJECT_TYPE REJECT_VALUE
                    REJECT_SAMPLE_VALUE DISTRIBUTION SCHEMA_NAME OBJECT_NAME
                    """), "=", NamedOptionValue)));

            gb.Rule(CreateExternalDataSourceStatement).CanBe(
                "CREATE", "EXTERNAL", "DATA", "SOURCE", ExternalObjectQualifiedName, "WITH",
                Parens(ExternalDataSourceOptionList));
            gb.Rule(ExternalDataSourceOptionList).Repeat(SeparatedBy(",", Seq(
                KeywordChoice("""
                    TYPE LOCATION RESOURCE_MANAGER_LOCATION DATABASE_NAME SHARD_MAP_NAME
                    CREDENTIAL CONNECTION_OPTIONS PUSHDOWN
                    """), "=", NamedOptionValue)));
        }

        public static void BuildBulkInsertGrammar(GrammarBuilder gb)
        {
            gb.Rule(BulkInsertStatement).CanBe(
                "BULK", "INSERT", QualifiedName, "FROM", Expression, Optional("WITH", Parens(BulkInsertOptionList)));
            gb.Rule(BulkInsertOptionList).Repeat(SeparatedBy(",", Choice(
                KeywordChoice("CHECK_CONSTRAINTS KEEPIDENTITY KEEPNULLS TABLOCK FIRE_TRIGGERS"),
                Seq(KeywordChoice("""
                    CODEPAGE DATAFILETYPE DATA_SOURCE ERRORFILE ERRORFILE_DATA_SOURCE
                    FIRSTROW FORMAT FIELDQUOTE FORMATFILE FORMATFILE_DATA_SOURCE
                    KILOBYTES_PER_BATCH LASTROW MAXERRORS ROWS_PER_BATCH ROWTERMINATOR
                    FIELDTERMINATOR BATCHSIZE
                    """), "=", NamedOptionValue))));
            gb.Rule(BulkInsertOptionList).CanBe("ORDER", Parens(CreateTableKeyColumnList));
            gb.Rule(BulkInsertOptionList).CanBe(BulkInsertOptionList, ",", "ORDER", Parens(CreateTableKeyColumnList));
        }

        public static void BuildSynapseGrammar(GrammarBuilder gb)
        {
            gb.Rule(PredictIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .CanBe(Choice("NAME", "MODEL", "DATA"));
            gb.Rule(FunctionCall).CanBe("PREDICT", Parens(PredictArgList));
            gb.Rule(PredictArgList).Repeat(SeparatedBy(",", PredictArg));
            gb.Rule(PredictArg).CanBe(PredictIdentifierTerm, "=", Expression, Optional("AS", PredictIdentifierTerm));
        }
    }
}
