using static DSLKIT.Terminals.GrammarPatterns;
using System.Collections.Generic;
using DSLKIT.NonTerminals;
using DSLKIT.Terminals;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlExtensionsGrammar
    {
        public static void BuildTriggerGrammar(
            GrammarBuilder gb,
            INonTerminal createTriggerHead,
            INonTerminal createTriggerFireClause,
            INonTerminal createTriggerEventList,
            INonTerminal createTriggerEvent,
            INonTerminal createTriggerWithOptionList,
            INonTerminal createTriggerWithOption,
            INonTerminal createTriggerStatement,
            INonTerminal createProcExecuteAsClause,
            INonTerminal createProcBodyBlock,
            INonTerminal strictIdentifierTerm,
            INonTerminal qualifiedName,
            INonTerminal dropTriggerStatement,
            INonTerminal dropIfExistsClause)
        {
            gb.Rule(createTriggerHead).CanBe("CREATE", Optional("OR", "ALTER"), "TRIGGER");
            gb.Rule(createTriggerHead).CanBe("ALTER", "TRIGGER");

            gb.Rule(createTriggerFireClause).CanBe(Choice("FOR", "AFTER"), createTriggerEventList);
            gb.Rule(createTriggerFireClause).CanBe("INSTEAD", "OF", createTriggerEventList);

            gb.Rule(createTriggerEventList).Repeat(SeparatedBy(",", createTriggerEvent));
            gb.Rule(createTriggerEvent)
                .CanBe(strictIdentifierTerm)
                .OneOf("INSERT", "UPDATE", "DELETE");

            gb.Rule(createTriggerWithOptionList).Repeat(SeparatedBy(",", createTriggerWithOption));
            gb.Rule(createTriggerWithOption)
                .CanBe(createProcExecuteAsClause)
                .OneOf("ENCRYPTION", "SCHEMABINDING", "NATIVE_COMPILATION");

            gb.Rule(createTriggerStatement).CanBe(
                createTriggerHead, qualifiedName, "ON", qualifiedName, Optional("WITH", createTriggerWithOptionList),
                createTriggerFireClause, "AS", createProcBodyBlock);
            gb.Rule(createTriggerStatement).CanBe(
                createTriggerHead, qualifiedName, "ON", qualifiedName, Optional("WITH", createTriggerWithOptionList),
                createTriggerFireClause, "NOT", "FOR", "REPLICATION", "AS", createProcBodyBlock);
            gb.Rule(createTriggerStatement).CanBe(createTriggerHead, qualifiedName, "ON", "ALL", "SERVER", createTriggerFireClause, "AS", createProcBodyBlock);
            gb.Rule(createTriggerStatement).CanBe(createTriggerHead, qualifiedName, "ON", "DATABASE", createTriggerFireClause, "AS", createProcBodyBlock);
            gb.Rule(createTriggerStatement).CanBe(createTriggerHead, qualifiedName, "ON", "ALL", "SERVER", "WITH", createTriggerWithOptionList, createTriggerFireClause, "AS", createProcBodyBlock);
            gb.Rule(createTriggerStatement).CanBe(createTriggerHead, qualifiedName, "ON", "DATABASE", "WITH", createTriggerWithOptionList, createTriggerFireClause, "AS", createProcBodyBlock);

            gb.Rule(dropTriggerStatement).CanBe("DROP", "TRIGGER", Optional(dropIfExistsClause), qualifiedName);
            gb.Rule(dropTriggerStatement).CanBe("DROP", "TRIGGER", Optional(dropIfExistsClause), qualifiedName, "ON", "DATABASE");
        }

        public static void BuildGraphGrammar(
            GrammarBuilder gb,
            INonTerminal matchGraphPattern,
            INonTerminal matchGraphPath,
            INonTerminal matchGraphStep,
            INonTerminal matchGraphStepChain,
            INonTerminal matchGraphShortestPath,
            INonTerminal matchGraphShortestPathBody,
            INonTerminal strictIdentifierTerm,
            ITerminal number)
        {
            var graphIdentifierTerm = gb.Rule("GraphIdentifierTerm");

            graphIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME", "SOURCE", "TARGET");
            gb.Rule(matchGraphPattern).CanBe(matchGraphPath);
            gb.Rule(matchGraphPattern).CanBe("SHORTEST_PATH", "(", matchGraphShortestPath, ")");
            gb.Rule(matchGraphPattern).CanBe(matchGraphPattern, "AND", matchGraphPath);
            gb.Rule(matchGraphPattern).CanBe(matchGraphPattern, "AND", "SHORTEST_PATH", "(", matchGraphShortestPath, ")");
            gb.Rule(matchGraphShortestPath).CanBe(matchGraphShortestPathBody, Optional("+"));
            gb.Rule(matchGraphShortestPath).CanBe(matchGraphShortestPathBody, "{", number, ",", number, "}");
            gb.Rule(matchGraphPath).CanBe(graphIdentifierTerm, Optional(matchGraphStepChain));
            gb.Rule(matchGraphShortestPathBody).CanBe(graphIdentifierTerm, "(", matchGraphStepChain, ")");
            gb.Rule(matchGraphStep)
                .CanBe("-", "(", graphIdentifierTerm, ")", "-", ">", graphIdentifierTerm)
                .Or("<", "-", "(", graphIdentifierTerm, ")", "-", graphIdentifierTerm)
                .Or("-", "(", graphIdentifierTerm, ")", "-", graphIdentifierTerm);
            gb.Rule(matchGraphStepChain).Repeat(OneOrMore(matchGraphStep));
        }

        public static void BuildMergeGrammar(GrammarBuilder gb)
        {
            var mergeTargetTable = gb.Rule("MergeTargetTable");
            var mergeSourceTable = gb.Rule("MergeSourceTable");
            var mergeOutputClauseOpt = gb.Rule("MergeOutputClauseOpt");
            var mergeOptionClauseOpt = gb.Rule("MergeOptionClauseOpt");
            var mergeWhenList = gb.Rule("MergeWhenList");
            var mergeWhen = gb.Rule("MergeWhen");
            var mergeMatchedAction = gb.Rule("MergeMatchedAction");
            var mergeNotMatchedAction = gb.Rule("MergeNotMatchedAction");
            var qualifiedName = gb.Rule("QualifiedName");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var tableHintLimitedList = gb.Rule("TableHintLimitedList");
            var tableSource = gb.Rule("TableSource");
            var dmlOutputClause = gb.Rule("DeleteOutputClause");
            var optionClause = gb.Rule("OptionClause");
            var topValue = gb.Rule("TopValue");
            var searchCondition = gb.Rule("SearchCondition");
            var updateSetList = gb.Rule("UpdateSetList");
            var insertColumnList = gb.Rule("InsertColumnList");
            var insertValueList = gb.Rule("InsertValueList");
            var mergeAliasTerm = gb.Rule("MergeAliasTerm");

            mergeAliasTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME", "SOURCE", "TARGET");
            mergeTargetTable.CanBe(qualifiedName, Optional("AS", mergeAliasTerm));
            mergeTargetTable.CanBe(qualifiedName, mergeAliasTerm);
            mergeTargetTable.CanBe(qualifiedName, "WITH", "(", tableHintLimitedList, ")", Optional("AS", mergeAliasTerm));
            mergeTargetTable.CanBe(qualifiedName, "WITH", "(", tableHintLimitedList, ")", mergeAliasTerm);
            mergeSourceTable.CanBe(tableSource);
            mergeOutputClauseOpt.CanBe(Optional(dmlOutputClause));
            mergeOptionClauseOpt.CanBe(Optional(optionClause));
            gb.Rule("MergeStatement").OneOf(
                Seq("MERGE", mergeTargetTable, "USING", mergeSourceTable, "ON", searchCondition, mergeWhenList, mergeOutputClauseOpt, mergeOptionClauseOpt),
                Seq("MERGE", "INTO", mergeTargetTable, "USING", mergeSourceTable, "ON", searchCondition, mergeWhenList, mergeOutputClauseOpt, mergeOptionClauseOpt),
                Seq("MERGE", "TOP", topValue, mergeTargetTable, "USING", mergeSourceTable, "ON", searchCondition, mergeWhenList, mergeOutputClauseOpt, mergeOptionClauseOpt),
                Seq("MERGE", "TOP", topValue, "PERCENT", mergeTargetTable, "USING", mergeSourceTable, "ON", searchCondition, mergeWhenList, mergeOutputClauseOpt, mergeOptionClauseOpt),
                Seq("MERGE", "TOP", topValue, "INTO", mergeTargetTable, "USING", mergeSourceTable, "ON", searchCondition, mergeWhenList, mergeOutputClauseOpt, mergeOptionClauseOpt),
                Seq("MERGE", "TOP", topValue, "PERCENT", "INTO", mergeTargetTable, "USING", mergeSourceTable, "ON", searchCondition, mergeWhenList, mergeOutputClauseOpt, mergeOptionClauseOpt));
            gb.Rule("MergeWhenList").Repeat(OneOrMore(mergeWhen));
            gb.Rule("MergeWhen").OneOf(
                Seq("WHEN", "MATCHED", "THEN", mergeMatchedAction),
                Seq("WHEN", "MATCHED", "AND", searchCondition, "THEN", mergeMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "THEN", mergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "AND", searchCondition, "THEN", mergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "TARGET", "THEN", mergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "TARGET", "AND", searchCondition, "THEN", mergeNotMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "SOURCE", "THEN", mergeMatchedAction),
                Seq("WHEN", "NOT", "MATCHED", "BY", "SOURCE", "AND", searchCondition, "THEN", mergeMatchedAction));
            gb.Rule("MergeMatchedAction").OneOf(
                Seq("UPDATE", "SET", updateSetList),
                "DELETE");
            gb.Rule("MergeNotMatchedAction").OneOf(
                Seq("INSERT", "(", insertColumnList, ")", "VALUES", "(", insertValueList, ")"),
                Seq("INSERT", "VALUES", "(", insertValueList, ")"),
                Seq("INSERT", "(", insertColumnList, ")", "DEFAULT", "VALUES"),
                Seq("INSERT", "DEFAULT", "VALUES"));
        }

        public static void BuildSecurityPolicyGrammar(
            GrammarBuilder gb,
            INonTerminal createSecurityPolicyStatement,
            INonTerminal alterSecurityPolicyStatement,
            INonTerminal securityPolicyClauseList,
            INonTerminal securityPolicyClause,
            INonTerminal securityPolicyOptionList,
            INonTerminal securityPolicyOption,
            INonTerminal securityPolicyOptionName,
            INonTerminal functionCall,
            INonTerminal qualifiedName)
        {
            gb.Rule(createSecurityPolicyStatement).CanBe(
                "CREATE", "SECURITY", "POLICY", qualifiedName, securityPolicyClauseList,
                Optional("WITH", "(", securityPolicyOptionList, ")"));
            gb.Rule(alterSecurityPolicyStatement).CanBe(
                "ALTER", "SECURITY", "POLICY", qualifiedName, securityPolicyClauseList,
                Optional("WITH", "(", securityPolicyOptionList, ")"));
            gb.Rule(securityPolicyClauseList).Repeat(SeparatedBy(",", securityPolicyClause));
            gb.Rule(securityPolicyClause)
                .CanBe("ADD", "FILTER", "PREDICATE", functionCall, "ON", qualifiedName)
                .Or("ADD", "BLOCK", "PREDICATE", functionCall, "ON", qualifiedName)
                .Or("DROP", "FILTER", "PREDICATE", "ON", qualifiedName)
                .Or("DROP", "BLOCK", "PREDICATE", "ON", qualifiedName);
            gb.Rule(securityPolicyOptionName).OneOf("STATE", "SCHEMABINDING");
            gb.Rule(securityPolicyOptionList).Repeat(SeparatedBy(",", securityPolicyOption));
            gb.Rule(securityPolicyOption).CanBe(securityPolicyOptionName, "=", Choice("ON", "OFF"));
        }

        public static void BuildExternalObjectGrammar(
            GrammarBuilder gb,
            INonTerminal createExternalTableStatement,
            INonTerminal externalTableOptionList,
            INonTerminal createExternalDataSourceStatement,
            INonTerminal externalDataSourceOptionList,
            INonTerminal qualifiedName,
            INonTerminal strictIdentifierTerm,
            INonTerminal createTableElementList,
            INonTerminal namedOptionValue)
        {
            var externalObjectIdentifierTerm = gb.Rule("ExternalObjectIdentifierTerm");
            var externalObjectQualifiedName = gb.Rule("ExternalObjectQualifiedName");

            externalObjectIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME");
            externalObjectQualifiedName.Repeat(SeparatedBy(".", externalObjectIdentifierTerm));
            externalObjectQualifiedName.CanBe(externalObjectQualifiedName, ".", ".", externalObjectIdentifierTerm);
            gb.Rule(createExternalTableStatement).CanBe(
                "CREATE", "EXTERNAL", "TABLE", qualifiedName, "(", createTableElementList,
                Optional(")", "WITH", "(", externalTableOptionList), ")");
            DefineNamedOptionList(
                gb,
                externalTableOptionList,
                namedOptionValue,
                "LOCATION",
                "DATA_SOURCE",
                "FILE_FORMAT",
                "REJECT_TYPE",
                "REJECT_VALUE",
                "REJECT_SAMPLE_VALUE",
                "DISTRIBUTION",
                "SCHEMA_NAME",
                "OBJECT_NAME");

            gb.Rule(createExternalDataSourceStatement).CanBe("CREATE", "EXTERNAL", "DATA", "SOURCE", externalObjectQualifiedName, "WITH", "(", externalDataSourceOptionList, ")");
            DefineNamedOptionList(
                gb,
                externalDataSourceOptionList,
                namedOptionValue,
                "TYPE",
                "LOCATION",
                "RESOURCE_MANAGER_LOCATION",
                "DATABASE_NAME",
                "SHARD_MAP_NAME",
                "CREDENTIAL",
                "CONNECTION_OPTIONS",
                "PUSHDOWN");
        }

        public static void BuildBulkInsertGrammar(
            GrammarBuilder gb,
            INonTerminal bulkInsertOptionList,
            INonTerminal qualifiedName,
            INonTerminal expression,
            INonTerminal namedOptionValue,
            INonTerminal createTableKeyColumnList)
        {
            gb.Rule("BulkInsertStatement").CanBe("BULK", "INSERT", qualifiedName, "FROM", expression);
            gb.Rule("BulkInsertStatement").CanBe("BULK", "INSERT", qualifiedName, "FROM", expression, "WITH", "(", bulkInsertOptionList, ")");
            DefineKeywordAndNamedOptionList(
                gb,
                bulkInsertOptionList,
                namedOptionValue,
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
            gb.Rule(bulkInsertOptionList).CanBe("ORDER", "(", createTableKeyColumnList, ")");
            gb.Rule(bulkInsertOptionList).CanBe(bulkInsertOptionList, ",", "ORDER", "(", createTableKeyColumnList, ")");
        }

        public static void BuildSynapseGrammar(
            GrammarBuilder gb,
            INonTerminal functionCall,
            INonTerminal predictArgList,
            INonTerminal predictArg,
            INonTerminal strictIdentifierTerm,
            INonTerminal expression)
        {
            var predictIdentifierTerm = gb.Rule("PredictIdentifierTerm");

            predictIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME", "MODEL", "DATA");
            gb.Rule(functionCall).CanBe("PREDICT", "(", predictArgList, ")");
            gb.Rule(predictArgList).Repeat(SeparatedBy(",", predictArg));
            gb.Rule(predictArg).CanBe(predictIdentifierTerm, "=", expression, Optional("AS", predictIdentifierTerm));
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
