using static DSLKIT.GrammarExamples.MsSql.SqlRules;
using static DSLKIT.Terminals.GrammarPatterns;
namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlSecurityAndAdminGrammar
    {
        public static void BuildPreQuery(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            gb.Rule(AdminIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME");
            gb.Rule(AdminIdentifierList).Repeat(SeparatedBy(",", AdminIdentifierTerm));

            gb.Rule(GrantPermissionSet)
                .CanBe("ALL", Optional("PRIVILEGES"))
                .Or(GrantPermissionList);
            gb.Rule(GrantPermissionList).Repeat(SeparatedBy(",", GrantPermissionItem));
            gb.Rule(GrantPermissionItem).CanBe(GrantPermission, Optional("(", AdminIdentifierList, ")"));

            gb.Rule(GrantPermission)
                .CanBe(GrantPermissionWord)
                .Or("VIEW", "DEFINITION")
                .Or("TAKE", "OWNERSHIP")
                .Or("CREATE", "ANY", "SCHEMA")
                .Or("VIEW", "ANY", "COLUMN", Choice("MASTER", "ENCRYPTION"), "KEY", "DEFINITION");

            gb.Rule(GrantPermissionWord)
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

            gb.Rule(GrantOnClause).CanBe("ON", Optional(GrantClassType, "::"), GrantSecurable);
            gb.Rule(GrantClassType).OneOf("LOGIN", "DATABASE", "OBJECT", "ROLE", "SCHEMA", "USER");
            gb.Rule(GrantSecurable).CanBe(StrictQualifiedName);

            gb.Rule(GrantPrincipalList).Repeat(SeparatedBy(",", GrantPrincipal));
            gb.Rule(GrantPrincipal)
                .CanBe(StrictQualifiedName)
                .Or("PUBLIC");

            gb.Rule(GrantStatement)
                .CanBe("GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList)
                .Or("GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList, "WITH", "GRANT", "OPTION")
                .Or("GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList, "AS", GrantPrincipal)
                .Or(
                    "GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList, "WITH", "GRANT",
                    "OPTION", "AS", GrantPrincipal);

            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(DbccDatabaseTarget)
                .CanBe(StrictIdentifierTerm)
                .Or(stringLiteral)
                .Or(UnicodeStringLiteral)
                .Or(number);
            gb.Rule(DbccCheckdbArguments)
                .CanBe(DbccDatabaseTarget, Optional(",", "NOINDEX"))
                .Or(DbccDatabaseTarget, ",", Choice("REPAIR_ALLOW_DATA_LOSS", "REPAIR_FAST", "REPAIR_REBUILD"));

            gb.Rule(DbccCheckdbOption)
                .OneOf("ALL_ERRORMSGS", "EXTENDED_LOGICAL_CHECKS", "NO_INFOMSGS",
                    "TABLOCK", "ESTIMATEONLY", "PHYSICAL_ONLY", "DATA_PURITY");
            gb.Rule(DbccOptionValue).CanBe(number);
            gb.Rule(DbccCheckdbOption).CanBe("MAXDOP", "=", DbccOptionValue);
            gb.Rule(DbccCheckdbOptionList).Repeat(SeparatedBy(",", DbccCheckdbOption));

            gb.Rule(DbccStatement)
                .CanBe("DBCC", "CHECKDB", Optional("(", DbccCheckdbArguments, ")"))
                .Or("DBCC", "CHECKDB", Optional("(", DbccCheckdbArguments, ")"), "WITH", DbccCheckdbOptionList);

            gb.Rule(DbccStatement).CanBe("DBCC", "DROPCLEANBUFFERS", Optional("WITH", "NO_INFOMSGS"));

            gb.Rule(DbccTraceNumbers).Repeat(SeparatedBy(",", number));
            gb.Rule(DbccTraceStatusArguments)
                .CanBe("(", Optional(DbccTraceNumbers), ")")
                .Or("(", Optional(DbccTraceNumbers, ","), "-", number, ")");
            gb.Rule(DbccStatement).CanBe("DBCC", "TRACESTATUS", DbccTraceStatusArguments, Optional("WITH", "NO_INFOMSGS"));

            gb.Rule(DbccStatement)
                .CanBe("DBCC", "TRACEON", "(", DbccTraceNumbers, Optional(",", "-", number), ")")
                .Or("DBCC", "TRACEON", "(", DbccTraceNumbers, Optional(",", "-", number), ")", "WITH", "NO_INFOMSGS");

            gb.Rule(DbccFreeProcCacheTarget)
                .CanBe(StrictIdentifierTerm)
                .Or(stringLiteral)
                .Or(UnicodeStringLiteral)
                .Or(number)
                .Or(gb.Rule(VariableReference));
            gb.Rule(DbccStatement)
                .CanBe("DBCC", "FREEPROCCACHE", Optional("(", DbccFreeProcCacheTarget, ")"))
                .Or("DBCC", "FREEPROCCACHE", Optional("(", DbccFreeProcCacheTarget, ")"), "WITH", "NO_INFOMSGS");

            gb.Rule(DbccShrinkFileTarget)
                .CanBe(StrictIdentifierTerm)
                .Or(stringLiteral)
                .Or(UnicodeStringLiteral)
                .Or(number);
            gb.Rule(DbccShrinkFileArguments)
                .CanBe(DbccShrinkFileTarget, Optional(",", number))
                .Or(DbccShrinkFileTarget, ",", Choice("EMPTYFILE", "NOTRUNCATE", "TRUNCATEONLY"))
                .Or(DbccShrinkFileTarget, ",", number, ",", Choice("NOTRUNCATE", "TRUNCATEONLY"));
            gb.Rule(DbccShrinkWaitOption)
                .CanBe("WAIT_AT_LOW_PRIORITY")
                .Or("WAIT_AT_LOW_PRIORITY", "(",
                "ABORT_AFTER_WAIT", "=", "SELF", ")")
                .Or("WAIT_AT_LOW_PRIORITY", "(",
                "ABORT_AFTER_WAIT", "=", "BLOCKERS", ")");
            gb.Rule(DbccStatement)
                .CanBe("DBCC", "SHRINKFILE", "(", DbccShrinkFileArguments, ")", Optional("WITH", "NO_INFOMSGS"))
                .Or(
                    "DBCC", "SHRINKFILE", "(", DbccShrinkFileArguments, ")", "WITH", DbccShrinkWaitOption,
                    Optional(",", "NO_INFOMSGS"));

            // These internal/undocumented commands are intentionally not treated as documented SQL Server syntax.
            gb.Rule(DbccLegacyCommand).OneOf("LOGINFO", "PAGE", "WRITEPAGE");
            if (context.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                gb.Rule(DbccLegacyCommand).CanBe("PDW_SHOWSPACEUSED");
            }

            gb.Rule(DbccStatement)
                .CanBe("DBCC", DbccLegacyCommand, Optional("(", DbccParamList, ")"))
                .Or("DBCC", DbccLegacyCommand, Optional("(", DbccParamList, ")"), "WITH", DbccOptionList);
            gb.Rule(DbccParamList).Repeat(SeparatedBy(",", DbccParam));
            gb.Rule(DbccParam).CanBe(Expression);
            gb.Rule(DbccOptionList).Repeat(SeparatedBy(",", DbccOption));
            gb.Rule(DbccOption).CanBe(DbccOptionName, Optional("=", DbccOptionValue));
            gb.Rule(DbccOptionName)
                .OneOf("NO_INFOMSGS", "ALL_ERRORMSGS", "MAXDOP", "TABLERESULTS");

            gb.Rule(DropProcStatement)
                .CanBe("DROP", "PROC", QualifiedName)
                .Or("DROP", "PROCEDURE", QualifiedName)
                .Or("DROP", "PROC", DropIfExistsClause, QualifiedName)
                .Or("DROP", "PROCEDURE", DropIfExistsClause, QualifiedName)
                .Or("DROP", "FUNCTION", QualifiedName)
                .Or("DROP", "FUNCTION", DropIfExistsClause, QualifiedName);
            gb.Rule(DropIfExistsClause).CanBe("IF", "EXISTS");

            gb.Rule(DropTableStatement).CanBe("DROP", "TABLE", Optional(DropIfExistsClause), DropTableTargetList);
            gb.Rule(DropTableTargetList).Repeat(SeparatedBy(",", QualifiedName));

            gb.Rule(DropViewStatement).CanBe("DROP", "VIEW", Optional(DropIfExistsClause), DropViewTargetList);
            gb.Rule(DropViewTargetList).Repeat(SeparatedBy(",", QualifiedName));

            gb.Rule(DropIndexStatement).CanBe("DROP", "INDEX", Optional(DropIfExistsClause), DropIndexSpecList);
            gb.Rule(DropIndexSpecList).Repeat(SeparatedBy(",", DropIndexSpec));
            gb.Rule(DropIndexSpec)
                .CanBe(QualifiedName, "ON", QualifiedName, Optional("WITH", "(", DropIndexOptionList, ")"))
                .Or(QualifiedName, ".", StrictIdentifierTerm);
            gb.Rule(DropIndexOptionList).Repeat(SeparatedBy(",", DropIndexOption));
            gb.Rule(DropIndexOption)
                .CanBe("MAXDOP", "=", Expression)
                .Or("ONLINE", "=", "ON")
                .Or("ONLINE", "=", "OFF")
                .Or("MOVE", "TO", DropMoveToTarget)
                .Or("MOVE", "TO", DropMoveToTarget, "FILESTREAM_ON", DropFileStreamTarget)
                .Or("FILESTREAM_ON", DropFileStreamTarget);
            gb.Rule(DropMoveToTarget)
                .CanBe(QualifiedName)
                .Or(QualifiedName, "(", AdminIdentifierTerm, ")");
            gb.Rule(DropFileStreamTarget)
                .CanBe(QualifiedName);

            gb.Rule(DropStatisticsStatement).CanBe("DROP", "STATISTICS", DropStatisticsTargetList);
            gb.Rule(DropStatisticsTargetList).Repeat(SeparatedBy(",", DropStatisticsTarget));
            gb.Rule(DropStatisticsTarget).CanBe(QualifiedName, ".", StrictIdentifierTerm);

            gb.Rule(DropDatabaseStatement).CanBe("DROP", "DATABASE", Optional(DropIfExistsClause), StrictIdentifierTerm);

            MsSqlExtensionsGrammar.BuildTriggerGrammar(gb);
            gb.Rule(DropTriggerStatement).CanBe("DROP", "TRIGGER", Optional(DropIfExistsClause), QualifiedName, "ON", "ALL", "SERVER");

            gb.Rule(CreateRoleStatement).CanBe("CREATE", "ROLE", Optional(StrictIdentifierTerm, "AUTHORIZATION"), StrictIdentifierTerm);

            gb.Rule(CreateSchemaStatement).CanBe("CREATE", "SCHEMA", SchemaNameClause);
            gb.Rule(SchemaNameClause)
                .CanBe(Optional("AUTHORIZATION"), StrictIdentifierTerm)
                .Or(StrictIdentifierTerm, "AUTHORIZATION", StrictIdentifierTerm);
        }

        public static void BuildPostQuery(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(StatisticsIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME");
            gb.Rule(StatisticsIdentifierList).Repeat(SeparatedBy(",", StatisticsIdentifierTerm));

            gb.Rule(TruncateStatement).CanBe("TRUNCATE", "TABLE", QualifiedName);

            gb.Rule(CreateTableAsSelectStatement).CanBe(
                "CREATE", "TABLE", QualifiedName, Optional("WITH", "(", CreateTableOptionList, ")"), "AS",
                QueryExpression);

            gb.Rule(AlterDatabaseTarget)
                .CanBe(StrictIdentifierTerm)
                .OneOf("CURRENT");
            gb.Rule(AlterDatabaseStatement)
                .CanBe("ALTER", "DATABASE", AlterDatabaseTarget, "SET", AlterDatabaseSetOption)
                .Or("ALTER", "DATABASE", "SCOPED", "CONFIGURATION", "CLEAR", StrictIdentifierTerm)
                .Or("ALTER", "DATABASE", "SCOPED", "CONFIGURATION", "SET", StrictIdentifierTerm, "=", Expression);
            gb.Rule(AlterDatabaseSetOnOffOption).OneOf(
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
            gb.Rule(AlterDatabaseSetEqualsOnOffOption).OneOf(
                "MEMORY_OPTIMIZED_ELEVATE_TO_SNAPSHOT");
            gb.Rule(AlterDatabaseSetModeOption).OneOf(
                "READ_ONLY",
                "READ_WRITE",
                "SINGLE_USER",
                "RESTRICTED_USER",
                "MULTI_USER",
                "ENABLE_BROKER",
                "DISABLE_BROKER",
                "NEW_BROKER",
                "ERROR_BROKER_CONVERSATIONS");
            gb.Rule(AlterDatabaseRecoveryModel).OneOf("FULL", "SIMPLE", "BULK_LOGGED");
            gb.Rule(AlterDatabasePageVerifyMode).OneOf("CHECKSUM", "NONE", "TORN_PAGE_DETECTION");
            gb.Rule(AlterDatabaseCursorDefaultMode).OneOf("LOCAL", "GLOBAL");
            gb.Rule(AlterDatabaseParameterizationMode).OneOf("SIMPLE", "FORCED");
            gb.Rule(AlterDatabaseTargetRecoveryUnit).OneOf("SECONDS", "MINUTES");
            gb.Rule(AlterDatabaseDelayedDurabilityMode).OneOf("DISABLED", "ALLOWED", "FORCED");
            gb.Rule(AlterDatabaseTerminationClause).OneOf(
                Seq("WITH", "NO_WAIT"),
                Seq("WITH", "ROLLBACK", "IMMEDIATE"),
                Seq("WITH", "ROLLBACK", "AFTER", Expression));
            gb.Rule(AlterDatabaseTerminationOpt).CanBe(Optional(AlterDatabaseTerminationClause));

            gb.Rule(AlterDatabaseSetOption)
                .CanBe(AlterDatabaseSetModeOption)
                .Or(AlterDatabaseSetOnOffOption, Choice("ON", "OFF"), AlterDatabaseTerminationOpt)
                .Or(AlterDatabaseSetEqualsOnOffOption, "=", Choice("ON", "OFF"))
                .Or("COMPATIBILITY_LEVEL", "=", Expression)
                .Or("RECOVERY", AlterDatabaseRecoveryModel)
                .Or("PAGE_VERIFY", AlterDatabasePageVerifyMode)
                .Or("CURSOR_DEFAULT", AlterDatabaseCursorDefaultMode)
                .Or("PARAMETERIZATION", AlterDatabaseParameterizationMode)
                .Or("TARGET_RECOVERY_TIME", "=", Expression, AlterDatabaseTargetRecoveryUnit)
                .Or("DELAYED_DURABILITY", "=", AlterDatabaseDelayedDurabilityMode)
                .Or("QUERY_STORE", "CLEAR", Optional("ALL"))
                .Or("QUERY_STORE", "=", Choice("ON", "OFF"))
                .Or("QUERY_STORE", Optional("=", "ON"), "(", IndexOptionList, ")")
                .Or("QUERY_STORE", "=", "OFF", "(", IndexOptionList, ")")
                .Or(Choice("AUTOMATIC_TUNING", "FILESTREAM"), "(", IndexOptionList, ")");

            gb.Rule(CreateLoginStatement)
                .CanBe(
                    "CREATE", "LOGIN", StrictIdentifierTerm, "WITH", CreateLoginPasswordSpec,
                    Optional(",", CreateLoginOptionList))
                .Or(
                    "CREATE", "LOGIN", StrictIdentifierTerm, "FROM", "WINDOWS",
                    Optional("WITH", CreateLoginWindowsOptionList))
                .Or(
                    "CREATE", "LOGIN", StrictIdentifierTerm, "FROM", "EXTERNAL", "PROVIDER",
                    Optional("WITH", "OBJECT_ID", "=", stringLiteral))
                .Or("CREATE", "LOGIN", StrictIdentifierTerm, "FROM", "CERTIFICATE", StrictIdentifierTerm)
                .Or("CREATE", "LOGIN", StrictIdentifierTerm, "FROM", "ASYMMETRIC", "KEY", StrictIdentifierTerm);
            gb.Rule(CreateLoginPasswordSpec)
                .CanBe("PASSWORD", "=", Expression, Optional("HASHED"))
                .Or("PASSWORD", "=", Expression, Optional("HASHED"), "MUST_CHANGE");
            gb.Rule(CreateLoginOptionList).Repeat(SeparatedBy(",", CreateLoginOption));
            gb.Rule(CreateLoginOption)
                .CanBe("SID", "=", Expression)
                .Or(Choice("DEFAULT_DATABASE", "DEFAULT_LANGUAGE"), "=", NamedOptionValue)
                .Or(Choice("CHECK_EXPIRATION", "CHECK_POLICY"), "=", IndexOnOffValue)
                .Or("CREDENTIAL", "=", NamedOptionValue);
            gb.Rule(CreateLoginWindowsOptionList).Repeat(SeparatedBy(",", CreateLoginWindowsOption));
            gb.Rule(CreateLoginWindowsOption).CanBe(Choice("DEFAULT_DATABASE", "DEFAULT_LANGUAGE"), "=", NamedOptionValue);

            gb.Rule(CreateUserStatement)
                .CanBe("CREATE", "USER", StrictIdentifierTerm, "FOR", "LOGIN", StrictIdentifierTerm)
                .Or("CREATE", "USER", StrictIdentifierTerm, "WITHOUT", "LOGIN");

            gb.Rule(CreateStatisticsStatement).CanBe(
                "CREATE", "STATISTICS", StrictIdentifierTerm, "ON", QualifiedName, "(", StatisticsIdentifierList,
                Optional(")", "WITH", "(", IndexOptionList), ")");

            gb.Rule(DropTypeStatement).CanBe("DROP", "TYPE", Optional("IF", "EXISTS"), QualifiedName);

            gb.Rule(DropColumnEncryptionKeyStatement).CanBe("DROP", "COLUMN", Choice("ENCRYPTION", "MASTER"), "KEY", StrictIdentifierTerm);

            gb.Rule(RevertStatement).OneOf(
                "REVERT",
                Seq("REVERT", "WITH", "COOKIE", "=", Expression));
            gb.Rule(DropEventSessionStatement).OneOf(
                Seq("DROP", "EVENT", "SESSION", StrictIdentifierTerm, "ON", "DATABASE"),
                Seq("DROP", "EVENT", "SESSION", StrictIdentifierTerm, "ON", "SERVER"));

            gb.Rule(CreateTypeStatement)
                .CanBe("CREATE", "TYPE", QualifiedName, "AS", TableTypeDefinition)
                .Or("CREATE", "TYPE", QualifiedName, "FROM", TypeSpec);

            gb.Rule(CheckpointStatement).CanBe("CHECKPOINT");
        }
    }
}
