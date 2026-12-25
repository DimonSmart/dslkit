using static DSLKIT.Terminals.GrammarPatterns;
namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlSecurityAndAdminGrammar
    {
        public static void BuildPreQuery(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var grantPermissionSet = gb.Rule("GrantPermissionSet");
            var grantPermissionList = gb.Rule("GrantPermissionList");
            var grantPermissionItem = gb.Rule("GrantPermissionItem");
            var grantPermission = gb.Rule("GrantPermission");
            var grantPermissionWord = gb.Rule("GrantPermissionWord");
            var grantOnClause = gb.Rule("GrantOnClause");
            var grantClassType = gb.Rule("GrantClassType");
            var grantSecurable = gb.Rule("GrantSecurable");
            var grantPrincipalList = gb.Rule("GrantPrincipalList");
            var grantPrincipal = gb.Rule("GrantPrincipal");
            var grantStatement = gb.Rule("GrantStatement");
            var dbccParamList = gb.Rule("DbccParamList");
            var dbccParam = gb.Rule("DbccParam");
            var dbccOptionList = gb.Rule("DbccOptionList");
            var dbccOption = gb.Rule("DbccOption");
            var dbccOptionName = gb.Rule("DbccOptionName");
            var dbccOptionValue = gb.Rule("DbccOptionValue");
            var dbccStatement = gb.Rule("DbccStatement");
            var dropProcStatement = gb.Rule("DropProcStatement");
            var dropIfExistsClause = gb.Rule("DropIfExistsClause");
            var dropTableStatement = gb.Rule("DropTableStatement");
            var dropTableTargetList = gb.Rule("DropTableTargetList");
            var dropViewStatement = gb.Rule("DropViewStatement");
            var dropViewTargetList = gb.Rule("DropViewTargetList");
            var dropIndexStatement = gb.Rule("DropIndexStatement");
            var dropIndexSpecList = gb.Rule("DropIndexSpecList");
            var dropIndexSpec = gb.Rule("DropIndexSpec");
            var dropIndexOptionList = gb.Rule("DropIndexOptionList");
            var dropIndexOption = gb.Rule("DropIndexOption");
            var dropMoveToTarget = gb.Rule("DropMoveToTarget");
            var dropFileStreamTarget = gb.Rule("DropFileStreamTarget");
            var dropStatisticsStatement = gb.Rule("DropStatisticsStatement");
            var dropStatisticsTargetList = gb.Rule("DropStatisticsTargetList");
            var dropStatisticsTarget = gb.Rule("DropStatisticsTarget");
            var dropDatabaseStatement = gb.Rule("DropDatabaseStatement");
            var createTriggerHead = gb.Rule("CreateTriggerHead");
            var createTriggerFireClause = gb.Rule("CreateTriggerFireClause");
            var createTriggerEventList = gb.Rule("CreateTriggerEventList");
            var createTriggerEvent = gb.Rule("CreateTriggerEvent");
            var createTriggerWithOptionList = gb.Rule("CreateTriggerWithOptionList");
            var createTriggerWithOption = gb.Rule("CreateTriggerWithOption");
            var createTriggerStatement = gb.Rule("CreateTriggerStatement");
            var createProcExecuteAsClause = gb.Rule("CreateProcExecuteAsClause");
            var createProcBodyBlock = gb.Rule("CreateProcBodyBlock");
            var dropTriggerStatement = gb.Rule("DropTriggerStatement");
            var createRoleStatement = gb.Rule("CreateRoleStatement");
            var createSchemaStatement = gb.Rule("CreateSchemaStatement");
            var schemaNameClause = gb.Rule("SchemaNameClause");
            var expression = gb.Rule("Expression");
            var qualifiedName = gb.Rule("QualifiedName");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var strictQualifiedName = gb.Rule("StrictQualifiedName");
            var adminIdentifierTerm = gb.Rule("AdminIdentifierTerm");
            var adminIdentifierList = gb.Rule("AdminIdentifierList");

            adminIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME");
            adminIdentifierList.Repeat(SeparatedBy(",", adminIdentifierTerm));

            grantPermissionSet.CanBe("ALL", Optional("PRIVILEGES"));
            grantPermissionSet.CanBe(grantPermissionList);
            grantPermissionList.Repeat(SeparatedBy(",", grantPermissionItem));
            grantPermissionItem.CanBe(grantPermission, Optional("(", adminIdentifierList, ")"));

            grantPermission.CanBe(grantPermissionWord);
            grantPermission.CanBe("VIEW", "DEFINITION");
            grantPermission.CanBe("TAKE", "OWNERSHIP");
            grantPermission.CanBe("CREATE", "ANY", "SCHEMA");
            grantPermission.CanBe("VIEW", "ANY", "COLUMN", Choice("MASTER", "ENCRYPTION"), "KEY", "DEFINITION");

            grantPermissionWord
                .OneOf(
                    "SELECT",
                    "INSERT",
                    "UPDATE",
                    "DELETE",
                    "EXECUTE",
                    "REFERENCES",
                    "CONNECT",
                    "ALTER",
                    "CONTROL",
                    "IMPERSONATE",
                    "RECEIVE",
                    "SEND");

            grantOnClause.CanBe("ON", Optional(grantClassType, "::"), grantSecurable);
            grantClassType.OneOf("LOGIN", "DATABASE", "OBJECT", "ROLE", "SCHEMA", "USER");
            grantSecurable.CanBe(strictQualifiedName);

            grantPrincipalList.Repeat(SeparatedBy(",", grantPrincipal));
            grantPrincipal.CanBe(strictQualifiedName);
            grantPrincipal.CanBe("PUBLIC");

            grantStatement.CanBe("GRANT", grantPermissionSet, Optional(grantOnClause), "TO", grantPrincipalList);
            grantStatement.CanBe("GRANT", grantPermissionSet, Optional(grantOnClause), "TO", grantPrincipalList, "WITH", "GRANT", "OPTION");
            grantStatement.CanBe("GRANT", grantPermissionSet, Optional(grantOnClause), "TO", grantPrincipalList, "AS", grantPrincipal);
            grantStatement.CanBe(
                "GRANT", grantPermissionSet, Optional(grantOnClause), "TO", grantPrincipalList, "WITH", "GRANT",
                "OPTION", "AS", grantPrincipal);

            var dbccDatabaseTarget = gb.Rule("DbccDatabaseTarget");
            var dbccCheckdbArguments = gb.Rule("DbccCheckdbArguments");
            var dbccCheckdbOption = gb.Rule("DbccCheckdbOption");
            var dbccCheckdbOptionList = gb.Rule("DbccCheckdbOptionList");
            var dbccTraceNumbers = gb.Rule("DbccTraceNumbers");
            var dbccTraceStatusArguments = gb.Rule("DbccTraceStatusArguments");
            var dbccFreeProcCacheTarget = gb.Rule("DbccFreeProcCacheTarget");
            var dbccShrinkFileTarget = gb.Rule("DbccShrinkFileTarget");
            var dbccShrinkFileArguments = gb.Rule("DbccShrinkFileArguments");
            var dbccShrinkWaitOption = gb.Rule("DbccShrinkWaitOption");
            var dbccLegacyCommand = gb.Rule("DbccLegacyCommand");
            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;
            var unicodeStringLiteral = gb.Rule("UnicodeStringLiteral");

            dbccDatabaseTarget.CanBe(strictIdentifierTerm);
            dbccDatabaseTarget.CanBe(stringLiteral);
            dbccDatabaseTarget.CanBe(unicodeStringLiteral);
            dbccDatabaseTarget.CanBe(number);
            dbccCheckdbArguments.CanBe(dbccDatabaseTarget, Optional(",", "NOINDEX"));
            dbccCheckdbArguments.CanBe(dbccDatabaseTarget, ",", Choice("REPAIR_ALLOW_DATA_LOSS", "REPAIR_FAST", "REPAIR_REBUILD"));

            dbccCheckdbOption
                .OneOf("ALL_ERRORMSGS", "EXTENDED_LOGICAL_CHECKS", "NO_INFOMSGS",
                    "TABLOCK", "ESTIMATEONLY", "PHYSICAL_ONLY", "DATA_PURITY");
            dbccOptionValue.CanBe(number);
            dbccCheckdbOption.CanBe("MAXDOP", "=", dbccOptionValue);
            dbccCheckdbOptionList.Repeat(SeparatedBy(",", dbccCheckdbOption));

            dbccStatement.CanBe("DBCC", "CHECKDB", Optional("(", dbccCheckdbArguments, ")"));
            dbccStatement.CanBe("DBCC", "CHECKDB", Optional("(", dbccCheckdbArguments, ")"), "WITH", dbccCheckdbOptionList);

            dbccStatement.CanBe("DBCC", "DROPCLEANBUFFERS", Optional("WITH", "NO_INFOMSGS"));

            dbccTraceNumbers.Repeat(SeparatedBy(",", number));
            dbccTraceStatusArguments.CanBe("(", Optional(dbccTraceNumbers), ")");
            dbccTraceStatusArguments.CanBe("(", Optional(dbccTraceNumbers, ","), "-", number, ")");
            dbccStatement.CanBe("DBCC", "TRACESTATUS", dbccTraceStatusArguments, Optional("WITH", "NO_INFOMSGS"));

            dbccStatement.CanBe("DBCC", "TRACEON", "(", dbccTraceNumbers, Optional(",", "-", number), ")");
            dbccStatement.CanBe("DBCC", "TRACEON", "(", dbccTraceNumbers, Optional(",", "-", number), ")", "WITH", "NO_INFOMSGS");

            dbccFreeProcCacheTarget.CanBe(strictIdentifierTerm);
            dbccFreeProcCacheTarget.CanBe(stringLiteral);
            dbccFreeProcCacheTarget.CanBe(unicodeStringLiteral);
            dbccFreeProcCacheTarget.CanBe(number);
            dbccFreeProcCacheTarget.CanBe(gb.Rule("VariableReference"));
            dbccStatement.CanBe("DBCC", "FREEPROCCACHE", Optional("(", dbccFreeProcCacheTarget, ")"));
            dbccStatement.CanBe("DBCC", "FREEPROCCACHE", Optional("(", dbccFreeProcCacheTarget, ")"), "WITH", "NO_INFOMSGS");

            dbccShrinkFileTarget.CanBe(strictIdentifierTerm);
            dbccShrinkFileTarget.CanBe(stringLiteral);
            dbccShrinkFileTarget.CanBe(unicodeStringLiteral);
            dbccShrinkFileTarget.CanBe(number);
            dbccShrinkFileArguments.CanBe(dbccShrinkFileTarget, Optional(",", number));
            dbccShrinkFileArguments.CanBe(dbccShrinkFileTarget, ",", Choice("EMPTYFILE", "NOTRUNCATE", "TRUNCATEONLY"));
            dbccShrinkFileArguments.CanBe(dbccShrinkFileTarget, ",", number, ",", Choice("NOTRUNCATE", "TRUNCATEONLY"));
            dbccShrinkWaitOption.CanBe("WAIT_AT_LOW_PRIORITY");
            dbccShrinkWaitOption.CanBe("WAIT_AT_LOW_PRIORITY", "(",
                "ABORT_AFTER_WAIT", "=", "SELF", ")");
            dbccShrinkWaitOption.CanBe("WAIT_AT_LOW_PRIORITY", "(",
                "ABORT_AFTER_WAIT", "=", "BLOCKERS", ")");
            dbccStatement.CanBe("DBCC", "SHRINKFILE", "(", dbccShrinkFileArguments, ")", Optional("WITH", "NO_INFOMSGS"));
            dbccStatement.CanBe(
                "DBCC", "SHRINKFILE", "(", dbccShrinkFileArguments, ")", "WITH", dbccShrinkWaitOption,
                Optional(",", "NO_INFOMSGS"));

            // These internal/undocumented commands are intentionally not treated as documented SQL Server syntax.
            dbccLegacyCommand.OneOf("LOGINFO", "PAGE", "WRITEPAGE");
            if (context.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                dbccLegacyCommand.CanBe("PDW_SHOWSPACEUSED");
            }

            dbccStatement.CanBe("DBCC", dbccLegacyCommand, Optional("(", dbccParamList, ")"));
            dbccStatement.CanBe("DBCC", dbccLegacyCommand, Optional("(", dbccParamList, ")"), "WITH", dbccOptionList);
            dbccParamList.Repeat(SeparatedBy(",", dbccParam));
            dbccParam.CanBe(expression);
            dbccOptionList.Repeat(SeparatedBy(",", dbccOption));
            dbccOption.CanBe(dbccOptionName, Optional("=", dbccOptionValue));
            dbccOptionName
                .OneOf("NO_INFOMSGS", "ALL_ERRORMSGS", "MAXDOP", "TABLERESULTS");

            dropProcStatement
                .CanBe("DROP", "PROC", qualifiedName)
                .Or("DROP", "PROCEDURE", qualifiedName)
                .Or("DROP", "PROC", dropIfExistsClause, qualifiedName)
                .Or("DROP", "PROCEDURE", dropIfExistsClause, qualifiedName)
                .Or("DROP", "FUNCTION", qualifiedName)
                .Or("DROP", "FUNCTION", dropIfExistsClause, qualifiedName);
            dropIfExistsClause.CanBe("IF", "EXISTS");

            dropTableStatement.CanBe("DROP", "TABLE", Optional(dropIfExistsClause), dropTableTargetList);
            dropTableTargetList.Repeat(SeparatedBy(",", qualifiedName));

            dropViewStatement.CanBe("DROP", "VIEW", Optional(dropIfExistsClause), dropViewTargetList);
            dropViewTargetList.Repeat(SeparatedBy(",", qualifiedName));

            dropIndexStatement.CanBe("DROP", "INDEX", Optional(dropIfExistsClause), dropIndexSpecList);
            dropIndexSpecList.Repeat(SeparatedBy(",", dropIndexSpec));
            dropIndexSpec.CanBe(qualifiedName, "ON", qualifiedName, Optional("WITH", "(", dropIndexOptionList, ")"));
            dropIndexSpec.CanBe(qualifiedName, ".", strictIdentifierTerm);
            dropIndexOptionList.Repeat(SeparatedBy(",", dropIndexOption));
            dropIndexOption
                .CanBe("MAXDOP", "=", expression)
                .Or("ONLINE", "=", "ON")
                .Or("ONLINE", "=", "OFF")
                .Or("MOVE", "TO", dropMoveToTarget)
                .Or("MOVE", "TO", dropMoveToTarget, "FILESTREAM_ON", dropFileStreamTarget)
                .Or("FILESTREAM_ON", dropFileStreamTarget);
            dropMoveToTarget
                .CanBe(qualifiedName)
                .Or(qualifiedName, "(", adminIdentifierTerm, ")");
            dropFileStreamTarget
                .CanBe(qualifiedName);

            dropStatisticsStatement.CanBe("DROP", "STATISTICS", dropStatisticsTargetList);
            dropStatisticsTargetList.Repeat(SeparatedBy(",", dropStatisticsTarget));
            dropStatisticsTarget.CanBe(qualifiedName, ".", strictIdentifierTerm);

            dropDatabaseStatement.CanBe("DROP", "DATABASE", Optional(dropIfExistsClause), strictIdentifierTerm);

            MsSqlExtensionsGrammar.BuildTriggerGrammar(
                gb,
                createTriggerHead,
                createTriggerFireClause,
                createTriggerEventList,
                createTriggerEvent,
                createTriggerWithOptionList,
                createTriggerWithOption,
                createTriggerStatement,
                createProcExecuteAsClause,
                createProcBodyBlock,
                strictIdentifierTerm,
                qualifiedName,
                dropTriggerStatement,
                dropIfExistsClause);
            dropTriggerStatement.CanBe("DROP", "TRIGGER", Optional(dropIfExistsClause), qualifiedName, "ON", "ALL", "SERVER");

            createRoleStatement.CanBe("CREATE", "ROLE", Optional(strictIdentifierTerm, "AUTHORIZATION"), strictIdentifierTerm);

            createSchemaStatement.CanBe("CREATE", "SCHEMA", schemaNameClause);
            schemaNameClause.CanBe(Optional("AUTHORIZATION"), strictIdentifierTerm);
            schemaNameClause.CanBe(strictIdentifierTerm, "AUTHORIZATION", strictIdentifierTerm);
        }

        public static void BuildPostQuery(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            var truncateStatement = gb.Rule("TruncateStatement");
            var createTableAsSelectStatement = gb.Rule("CreateTableAsSelectStatement");
            var createTableOptionList = gb.Rule("CreateTableOptionList");
            var alterDatabaseStatement = gb.Rule("AlterDatabaseStatement");
            var alterDatabaseSetOption = gb.Rule("AlterDatabaseSetOption");
            var alterDatabaseSetOnOffOption = gb.Rule("AlterDatabaseSetOnOffOption");
            var alterDatabaseSetEqualsOnOffOption = gb.Rule("AlterDatabaseSetEqualsOnOffOption");
            var alterDatabaseSetModeOption = gb.Rule("AlterDatabaseSetModeOption");
            var alterDatabaseRecoveryModel = gb.Rule("AlterDatabaseRecoveryModel");
            var alterDatabasePageVerifyMode = gb.Rule("AlterDatabasePageVerifyMode");
            var alterDatabaseCursorDefaultMode = gb.Rule("AlterDatabaseCursorDefaultMode");
            var alterDatabaseParameterizationMode = gb.Rule("AlterDatabaseParameterizationMode");
            var alterDatabaseTargetRecoveryUnit = gb.Rule("AlterDatabaseTargetRecoveryUnit");
            var alterDatabaseDelayedDurabilityMode = gb.Rule("AlterDatabaseDelayedDurabilityMode");
            var alterDatabaseTerminationClause = gb.Rule("AlterDatabaseTerminationClause");
            var alterDatabaseTerminationOpt = gb.Rule("AlterDatabaseTerminationOpt");
            var createLoginPasswordSpec = gb.Rule("CreateLoginPasswordSpec");
            var createLoginOptionList = gb.Rule("CreateLoginOptionList");
            var createLoginOption = gb.Rule("CreateLoginOption");
            var createLoginWindowsOptionList = gb.Rule("CreateLoginWindowsOptionList");
            var createLoginWindowsOption = gb.Rule("CreateLoginWindowsOption");
            var createLoginStatement = gb.Rule("CreateLoginStatement");
            var createUserStatement = gb.Rule("CreateUserStatement");
            var createStatisticsStatement = gb.Rule("CreateStatisticsStatement");
            var dropTypeStatement = gb.Rule("DropTypeStatement");
            var dropColumnEncryptionKeyStatement = gb.Rule("DropColumnEncryptionKeyStatement");
            var revertStatement = gb.Rule("RevertStatement");
            var dropEventSessionStatement = gb.Rule("DropEventSessionStatement");
            var createTypeStatement = gb.Rule("CreateTypeStatement");
            var tableTypeDefinition = gb.Rule("TableTypeDefinition");
            var checkpointStatement = gb.Rule("CheckpointStatement");
            var expression = gb.Rule("Expression");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var namedOptionValue = gb.Rule("NamedOptionValue");
            var qualifiedName = gb.Rule("QualifiedName");
            var typeSpec = gb.Rule("TypeSpec");
            var indexOptionList = gb.Rule("IndexOptionList");
            var indexOnOffValue = gb.Rule("IndexOnOffValue");
            var queryExpression = gb.Rule("QueryExpression");
            var stringLiteral = context.StringLiteralTerminal;
            var alterDatabaseTarget = gb.Rule("AlterDatabaseTarget");
            var statisticsIdentifierTerm = gb.Rule("StatisticsIdentifierTerm");
            var statisticsIdentifierList = gb.Rule("StatisticsIdentifierList");

            statisticsIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME");
            statisticsIdentifierList.Repeat(SeparatedBy(",", statisticsIdentifierTerm));

            truncateStatement.CanBe("TRUNCATE", "TABLE", qualifiedName);

            createTableAsSelectStatement.CanBe(
                "CREATE", "TABLE", qualifiedName, Optional("WITH", "(", createTableOptionList, ")"), "AS",
                queryExpression);

            alterDatabaseTarget
                .CanBe(strictIdentifierTerm)
                .OneOf("CURRENT");
            alterDatabaseStatement.CanBe("ALTER", "DATABASE", alterDatabaseTarget, "SET", alterDatabaseSetOption);
            alterDatabaseStatement.CanBe("ALTER", "DATABASE", "SCOPED", "CONFIGURATION", "CLEAR", strictIdentifierTerm);
            alterDatabaseStatement.CanBe("ALTER", "DATABASE", "SCOPED", "CONFIGURATION", "SET", strictIdentifierTerm, "=", expression);
            alterDatabaseSetOnOffOption.OneOf(
                "ALLOW_SNAPSHOT_ISOLATION",
                "AUTO_CREATE_STATISTICS",
                "AUTO_UPDATE_STATISTICS",
                "AUTO_UPDATE_STATISTICS_ASYNC",
                "ANSI_NULL_DEFAULT",
                "ANSI_NULLS",
                "ANSI_PADDING",
                "ANSI_WARNINGS",
                "ARITHABORT",
                "AUTO_CLOSE",
                "AUTO_SHRINK",
                "CONCAT_NULL_YIELDS_NULL",
                "CURSOR_CLOSE_ON_COMMIT",
                "DATE_CORRELATION_OPTIMIZATION",
                "DB_CHAINING",
                "HONOR_BROKER_PRIORITY",
                "QUOTED_IDENTIFIER",
                "NUMERIC_ROUNDABORT",
                "READ_COMMITTED_SNAPSHOT",
                "RECURSIVE_TRIGGERS",
                "TRUSTWORTHY");
            alterDatabaseSetEqualsOnOffOption.OneOf(
                "MEMORY_OPTIMIZED_ELEVATE_TO_SNAPSHOT");
            alterDatabaseSetModeOption.OneOf(
                "READ_ONLY",
                "READ_WRITE",
                "SINGLE_USER",
                "RESTRICTED_USER",
                "MULTI_USER",
                "ENABLE_BROKER",
                "DISABLE_BROKER",
                "NEW_BROKER",
                "ERROR_BROKER_CONVERSATIONS");
            alterDatabaseRecoveryModel.OneOf("FULL", "SIMPLE", "BULK_LOGGED");
            alterDatabasePageVerifyMode.OneOf("CHECKSUM", "NONE", "TORN_PAGE_DETECTION");
            alterDatabaseCursorDefaultMode.OneOf("LOCAL", "GLOBAL");
            alterDatabaseParameterizationMode.OneOf("SIMPLE", "FORCED");
            alterDatabaseTargetRecoveryUnit.OneOf("SECONDS", "MINUTES");
            alterDatabaseDelayedDurabilityMode.OneOf("DISABLED", "ALLOWED", "FORCED");
            alterDatabaseTerminationClause.OneOf(
                Seq("WITH", "NO_WAIT"),
                Seq("WITH", "ROLLBACK", "IMMEDIATE"),
                Seq("WITH", "ROLLBACK", "AFTER", expression));
            alterDatabaseTerminationOpt.CanBe(Optional(alterDatabaseTerminationClause));

            alterDatabaseSetOption.CanBe(alterDatabaseSetModeOption);
            alterDatabaseSetOption.CanBe(alterDatabaseSetOnOffOption, Choice("ON", "OFF"), alterDatabaseTerminationOpt);
            alterDatabaseSetOption.CanBe(alterDatabaseSetEqualsOnOffOption, "=", Choice("ON", "OFF"));
            alterDatabaseSetOption.CanBe("COMPATIBILITY_LEVEL", "=", expression);
            alterDatabaseSetOption.CanBe("RECOVERY", alterDatabaseRecoveryModel);
            alterDatabaseSetOption.CanBe("PAGE_VERIFY", alterDatabasePageVerifyMode);
            alterDatabaseSetOption.CanBe("CURSOR_DEFAULT", alterDatabaseCursorDefaultMode);
            alterDatabaseSetOption.CanBe("PARAMETERIZATION", alterDatabaseParameterizationMode);
            alterDatabaseSetOption.CanBe("TARGET_RECOVERY_TIME", "=", expression, alterDatabaseTargetRecoveryUnit);
            alterDatabaseSetOption.CanBe("DELAYED_DURABILITY", "=", alterDatabaseDelayedDurabilityMode);
            alterDatabaseSetOption.CanBe("QUERY_STORE", "CLEAR", Optional("ALL"));
            alterDatabaseSetOption.CanBe("QUERY_STORE", "=", Choice("ON", "OFF"));
            alterDatabaseSetOption.CanBe("QUERY_STORE", Optional("=", "ON"), "(", indexOptionList, ")");
            alterDatabaseSetOption.CanBe("QUERY_STORE", "=", "OFF", "(", indexOptionList, ")");
            alterDatabaseSetOption.CanBe(Choice("AUTOMATIC_TUNING", "FILESTREAM"), "(", indexOptionList, ")");

            createLoginStatement.CanBe(
                "CREATE", "LOGIN", strictIdentifierTerm, "WITH", createLoginPasswordSpec,
                Optional(",", createLoginOptionList));
            createLoginStatement.CanBe(
                "CREATE", "LOGIN", strictIdentifierTerm, "FROM", "WINDOWS",
                Optional("WITH", createLoginWindowsOptionList));
            createLoginStatement.CanBe(
                "CREATE", "LOGIN", strictIdentifierTerm, "FROM", "EXTERNAL", "PROVIDER",
                Optional("WITH", "OBJECT_ID", "=", stringLiteral));
            createLoginStatement.CanBe("CREATE", "LOGIN", strictIdentifierTerm, "FROM", "CERTIFICATE", strictIdentifierTerm);
            createLoginStatement.CanBe("CREATE", "LOGIN", strictIdentifierTerm, "FROM", "ASYMMETRIC", "KEY", strictIdentifierTerm);
            createLoginPasswordSpec.CanBe("PASSWORD", "=", expression, Optional("HASHED"));
            createLoginPasswordSpec.CanBe("PASSWORD", "=", expression, Optional("HASHED"), "MUST_CHANGE");
            createLoginOptionList.Repeat(SeparatedBy(",", createLoginOption));
            createLoginOption.CanBe("SID", "=", expression);
            createLoginOption.CanBe(Choice("DEFAULT_DATABASE", "DEFAULT_LANGUAGE"), "=", namedOptionValue);
            createLoginOption.CanBe(Choice("CHECK_EXPIRATION", "CHECK_POLICY"), "=", indexOnOffValue);
            createLoginOption.CanBe("CREDENTIAL", "=", namedOptionValue);
            createLoginWindowsOptionList.Repeat(SeparatedBy(",", createLoginWindowsOption));
            createLoginWindowsOption.CanBe(Choice("DEFAULT_DATABASE", "DEFAULT_LANGUAGE"), "=", namedOptionValue);

            createUserStatement.CanBe("CREATE", "USER", strictIdentifierTerm, "FOR", "LOGIN", strictIdentifierTerm);
            createUserStatement.CanBe("CREATE", "USER", strictIdentifierTerm, "WITHOUT", "LOGIN");

            createStatisticsStatement.CanBe(
                "CREATE", "STATISTICS", strictIdentifierTerm, "ON", qualifiedName, "(", statisticsIdentifierList,
                Optional(")", "WITH", "(", indexOptionList), ")");

            dropTypeStatement.CanBe("DROP", "TYPE", Optional("IF", "EXISTS"), qualifiedName);

            dropColumnEncryptionKeyStatement.CanBe("DROP", "COLUMN", Choice("ENCRYPTION", "MASTER"), "KEY", strictIdentifierTerm);

            revertStatement.OneOf(
                "REVERT",
                Seq("REVERT", "WITH", "COOKIE", "=", expression));
            dropEventSessionStatement.OneOf(
                Seq("DROP", "EVENT", "SESSION", strictIdentifierTerm, "ON", "DATABASE"),
                Seq("DROP", "EVENT", "SESSION", strictIdentifierTerm, "ON", "SERVER"));

            createTypeStatement.CanBe("CREATE", "TYPE", qualifiedName, "AS", tableTypeDefinition);
            createTypeStatement.CanBe("CREATE", "TYPE", qualifiedName, "FROM", typeSpec);

            checkpointStatement.CanBe("CHECKPOINT");
        }
    }
}
