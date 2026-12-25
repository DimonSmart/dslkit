using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;
using System.Collections.Generic;
using DSLKIT.NonTerminals;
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
                .OneOf("INSERT", "UPDATE", "DELETE");

            gb.Rule(CreateTriggerWithOptionList).Repeat(SeparatedBy(",", CreateTriggerWithOption));
            gb.Rule(CreateTriggerWithOption)
                .CanBe(CreateProcExecuteAsClause)
                .OneOf("ENCRYPTION", "SCHEMABINDING", "NATIVE_COMPILATION");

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
                .OneOf("NAME", "SOURCE", "TARGET");
            gb.Rule(MatchGraphPattern).CanBe(MatchGraphPath);
            gb.Rule(MatchGraphPattern).CanBe("SHORTEST_PATH", "(", MatchGraphShortestPath, ")");
            gb.Rule(MatchGraphPattern).CanBe(MatchGraphPattern, "AND", MatchGraphPath);
            gb.Rule(MatchGraphPattern).CanBe(MatchGraphPattern, "AND", "SHORTEST_PATH", "(", MatchGraphShortestPath, ")");
            gb.Rule(MatchGraphShortestPath).CanBe(MatchGraphShortestPathBody, Optional("+"));
            gb.Rule(MatchGraphShortestPath).CanBe(MatchGraphShortestPathBody, "{", number, ",", number, "}");
            gb.Rule(MatchGraphPath).CanBe(GraphIdentifierTerm, Optional(MatchGraphStepChain));
            gb.Rule(MatchGraphShortestPathBody).CanBe(GraphIdentifierTerm, "(", MatchGraphStepChain, ")");
            gb.Rule(MatchGraphStep)
                .CanBe("-", "(", GraphIdentifierTerm, ")", "-", ">", GraphIdentifierTerm)
                .Or("<", "-", "(", GraphIdentifierTerm, ")", "-", GraphIdentifierTerm)
                .Or("-", "(", GraphIdentifierTerm, ")", "-", GraphIdentifierTerm);
            gb.Rule(MatchGraphStepChain).Repeat(OneOrMore(MatchGraphStep));
        }

        public static void BuildMergeGrammar(GrammarBuilder gb)
        {
            gb.Rule(MergeAliasTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME", "SOURCE", "TARGET");
            gb.Rule(MergeTargetTable)
                .CanBe(QualifiedName, Optional("AS", MergeAliasTerm))
                .Or(QualifiedName, MergeAliasTerm)
                .Or(QualifiedName, "WITH", "(", TableHintLimitedList, ")", Optional("AS", MergeAliasTerm))
                .Or(QualifiedName, "WITH", "(", TableHintLimitedList, ")", MergeAliasTerm);
            gb.Rule(MergeSourceTable).CanBe(TableSource);
            gb.Rule(MergeOutputClauseOpt).CanBe(Optional(DeleteOutputClause));
            gb.Rule(MergeOptionClauseOpt).CanBe(Optional(OptionClause));
            gb.Rule(MergeStatement).OneOf(
                Seq("MERGE", MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList, MergeOutputClauseOpt, MergeOptionClauseOpt),
                Seq("MERGE", "INTO", MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList, MergeOutputClauseOpt, MergeOptionClauseOpt),
                Seq("MERGE", "TOP", TopValue, MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList, MergeOutputClauseOpt, MergeOptionClauseOpt),
                Seq("MERGE", "TOP", TopValue, "PERCENT", MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList, MergeOutputClauseOpt, MergeOptionClauseOpt),
                Seq("MERGE", "TOP", TopValue, "INTO", MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList, MergeOutputClauseOpt, MergeOptionClauseOpt),
                Seq("MERGE", "TOP", TopValue, "PERCENT", "INTO", MergeTargetTable, "USING", MergeSourceTable, "ON", SearchCondition, MergeWhenList, MergeOutputClauseOpt, MergeOptionClauseOpt));
            gb.Rule(MergeWhenList).Repeat(OneOrMore(MergeWhen));
            gb.Rule(MergeWhen).OneOf(
                Seq("WHEN", "MATCHED", "THEN", MergeMatchedAction),
                Seq("WHEN", "MATCHED", "AND", SearchCondition, "THEN", MergeMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "THEN", MergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "AND", SearchCondition, "THEN", MergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "TARGET", "THEN", MergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "TARGET", "AND", SearchCondition, "THEN", MergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "SOURCE", "THEN", MergeMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "SOURCE", "AND", SearchCondition, "THEN", MergeMatchedAction));
            gb.Rule(MergeMatchedAction).OneOf(
                Seq("UPDATE", "SET", UpdateSetList),
                "DELETE");
            gb.Rule(MergeNotMatchedAction).OneOf(
                Seq("INSERT", "(", InsertColumnList, ")", "VALUES", "(", InsertValueList, ")"),
                Seq("INSERT", "VALUES", "(", InsertValueList, ")"),
                Seq("INSERT", "(", InsertColumnList, ")", "DEFAULT", "VALUES"),
                Seq("INSERT", "DEFAULT", "VALUES"));
        }

        public static void BuildSecurityPolicyGrammar(GrammarBuilder gb)
        {
            gb.Rule(CreateSecurityPolicyStatement).CanBe(
                "CREATE", "SECURITY", "POLICY", QualifiedName, SecurityPolicyClauseList,
                Optional("WITH", "(", SecurityPolicyOptionList, ")"));
            gb.Rule(AlterSecurityPolicyStatement).CanBe(
                "ALTER", "SECURITY", "POLICY", QualifiedName, SecurityPolicyClauseList,
                Optional("WITH", "(", SecurityPolicyOptionList, ")"));
            gb.Rule(SecurityPolicyClauseList).Repeat(SeparatedBy(",", SecurityPolicyClause));
            gb.Rule(SecurityPolicyClause)
                .CanBe("ADD", "FILTER", "PREDICATE", FunctionCall, "ON", QualifiedName)
                .Or("ADD", "BLOCK", "PREDICATE", FunctionCall, "ON", QualifiedName)
                .Or("DROP", "FILTER", "PREDICATE", "ON", QualifiedName)
                .Or("DROP", "BLOCK", "PREDICATE", "ON", QualifiedName);
            gb.Rule(SecurityPolicyOptionName).OneOf("STATE", "SCHEMABINDING");
            gb.Rule(SecurityPolicyOptionList).Repeat(SeparatedBy(",", SecurityPolicyOption));
            gb.Rule(SecurityPolicyOption).CanBe(SecurityPolicyOptionName, "=", Choice("ON", "OFF"));
        }

        public static void BuildExternalObjectGrammar(GrammarBuilder gb)
        {
            gb.Rule(ExternalObjectIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME");
            gb.Rule(ExternalObjectQualifiedName).Repeat(SeparatedBy(".", ExternalObjectIdentifierTerm));
            gb.Rule(ExternalObjectQualifiedName).CanBe(ExternalObjectQualifiedName, ".", ".", ExternalObjectIdentifierTerm);
            gb.Rule(CreateExternalTableStatement).CanBe(
                "CREATE", "EXTERNAL", "TABLE", QualifiedName, "(", CreateTableElementList,
                Optional(")", "WITH", "(", ExternalTableOptionList), ")");
            DefineNamedOptionList(
                gb,
                ExternalTableOptionList,
                NamedOptionValue,
                "LOCATION",
                "DATA_SOURCE",
                "FILE_FORMAT",
                "REJECT_TYPE",
                "REJECT_VALUE",
                "REJECT_SAMPLE_VALUE",
                "DISTRIBUTION",
                "SCHEMA_NAME",
                "OBJECT_NAME");

            gb.Rule(CreateExternalDataSourceStatement).CanBe("CREATE", "EXTERNAL", "DATA", "SOURCE", ExternalObjectQualifiedName, "WITH", "(", ExternalDataSourceOptionList, ")");
            DefineNamedOptionList(
                gb,
                ExternalDataSourceOptionList,
                NamedOptionValue,
                "TYPE",
                "LOCATION",
                "RESOURCE_MANAGER_LOCATION",
                "DATABASE_NAME",
                "SHARD_MAP_NAME",
                "CREDENTIAL",
                "CONNECTION_OPTIONS",
                "PUSHDOWN");
        }

        public static void BuildBulkInsertGrammar(GrammarBuilder gb)
        {
            gb.Rule(BulkInsertStatement)
                .CanBe("BULK", "INSERT", QualifiedName, "FROM", Expression)
                .Or("BULK", "INSERT", QualifiedName, "FROM", Expression, "WITH", "(", BulkInsertOptionList, ")");
            DefineKeywordAndNamedOptionList(
                gb,
                BulkInsertOptionList,
                NamedOptionValue,
                ["CHECK_CONSTRAINTS", "KEEPIDENTITY", "KEEPNULLS", "TABLOCK", "FIRE_TRIGGERS"],
                [
                    "CODEPAGE",
                    "DATAFILETYPE",
                    "DATA_SOURCE",
                    "ERRORFILE",
                    "ERRORFILE_DATA_SOURCE",
                    "FIRSTROW",
                    "FORMAT",
                    "FIELDQUOTE",
                    "FORMATFILE",
                    "FORMATFILE_DATA_SOURCE",
                    "KILOBYTES_PER_BATCH",
                    "LASTROW",
                    "MAXERRORS",
                    "ROWS_PER_BATCH",
                    "ROWTERMINATOR",
                    "FIELDTERMINATOR",
                    "BATCHSIZE"
                ]);
            gb.Rule(BulkInsertOptionList).CanBe("ORDER", "(", CreateTableKeyColumnList, ")");
            gb.Rule(BulkInsertOptionList).CanBe(BulkInsertOptionList, ",", "ORDER", "(", CreateTableKeyColumnList, ")");
        }

        public static void BuildSynapseGrammar(GrammarBuilder gb)
        {
            gb.Rule(PredictIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME", "MODEL", "DATA");
            gb.Rule(FunctionCall).CanBe("PREDICT", "(", PredictArgList, ")");
            gb.Rule(PredictArgList).Repeat(SeparatedBy(",", PredictArg));
            gb.Rule(PredictArg).CanBe(PredictIdentifierTerm, "=", Expression, Optional("AS", PredictIdentifierTerm));
        }

        private static void DefineNamedOptionList(
            GrammarBuilder gb,
            INonTerminal list,
            INonTerminal namedOptionValue,
            params string[] optionNames)
        {
            foreach (var optionName in optionNames)
            {
                gb.Rule(list).CanBe(optionName, "=", namedOptionValue);
            }

            foreach (var optionName in optionNames)
            {
                gb.Rule(list).CanBe(list, ",", optionName, "=", namedOptionValue);
            }
        }

        private static void DefineKeywordAndNamedOptionList(
            GrammarBuilder gb,
            INonTerminal list,
            INonTerminal namedOptionValue,
            IEnumerable<string> keywordOptionNames,
            IEnumerable<string> namedOptionNames)
        {
            foreach (var optionName in keywordOptionNames)
            {
                gb.Rule(list).CanBe(optionName);
            }

            foreach (var optionName in namedOptionNames)
            {
                gb.Rule(list).CanBe(optionName, "=", namedOptionValue);
            }

            foreach (var optionName in keywordOptionNames)
            {
                gb.Rule(list).CanBe(list, ",", optionName);
            }

            foreach (var optionName in namedOptionNames)
            {
                gb.Rule(list).CanBe(list, ",", optionName, "=", namedOptionValue);
            }
        }
    }
}
