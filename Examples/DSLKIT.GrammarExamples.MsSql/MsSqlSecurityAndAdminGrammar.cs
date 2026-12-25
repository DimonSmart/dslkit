using static DSLKIT.GrammarExamples.MsSql.SqlRule;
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
                .CanBe("NAME");
            gb.Rule(AdminIdentifierList).Repeat(SeparatedBy(",", AdminIdentifierTerm));

            gb.Rule(GrantPermissionSet).OneOf(["ALL", Optional("PRIVILEGES")], [GrantPermissionList]);
            gb.Rule(GrantPermissionList).Repeat(SeparatedBy(",", GrantPermissionItem));
            gb.Rule(GrantPermissionItem).CanBe(GrantPermission, Optional(Parens(AdminIdentifierList)));

            gb.Rule(GrantPermission).OneOf(
                [GrantPermissionWord], ["VIEW", "DEFINITION"], ["TAKE", "OWNERSHIP"], ["CREATE", "ANY", "SCHEMA"],
                ["VIEW", "ANY", "COLUMN", Choice("MASTER", "ENCRYPTION"), "KEY", "DEFINITION"]);

            gb.Rule(GrantPermissionWord).CanBe(KeywordChoice("""
                SELECT INSERT UPDATE DELETE EXECUTE REFERENCES CONNECT ALTER CONTROL IMPERSONATE RECEIVE
                SEND
                """));

            gb.Rule(GrantOnClause).CanBe("ON", Optional(GrantClassType, "::"), GrantSecurable);
            gb.Rule(GrantClassType).CanBe(Choice("LOGIN", "DATABASE", "OBJECT", "ROLE", "SCHEMA", "USER"));
            gb.Rule(GrantSecurable).CanBe(StrictQualifiedName);

            gb.Rule(GrantPrincipalList).Repeat(SeparatedBy(",", GrantPrincipal));
            gb.Rule(GrantPrincipal)
                .CanBe(StrictQualifiedName)
                .Or("PUBLIC");

            gb.Rule(GrantStatement).OneOf(
                ["GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList],
                ["GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList, "WITH", "GRANT", "OPTION"],
                ["GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList, "AS", GrantPrincipal],
                ["GRANT", GrantPermissionSet, Optional(GrantOnClause), "TO", GrantPrincipalList, "WITH", "GRANT", "OPTION", "AS", GrantPrincipal]);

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
                .CanBe(Choice(
                    "ALL_ERRORMSGS",
                    "EXTENDED_LOGICAL_CHECKS",
                    "NO_INFOMSGS",
                    "TABLOCK",
                    "ESTIMATEONLY",
                    "PHYSICAL_ONLY",
                    "DATA_PURITY"));
            gb.Rule(DbccOptionValue).CanBe(number);
            gb.Rule(DbccCheckdbOption).CanBe("MAXDOP", "=", DbccOptionValue);
            gb.Rule(DbccCheckdbOptionList).Repeat(SeparatedBy(",", DbccCheckdbOption));

            gb.Rule(DbccStatement)
                .CanBe("DBCC", "CHECKDB", Optional(Parens(DbccCheckdbArguments)))
                .Or("DBCC", "CHECKDB", Optional(Parens(DbccCheckdbArguments)), "WITH", DbccCheckdbOptionList);

            gb.Rule(DbccStatement).CanBe("DBCC", "DROPCLEANBUFFERS", Optional("WITH", "NO_INFOMSGS"));

            gb.Rule(DbccTraceNumbers).Repeat(SeparatedBy(",", number));
            gb.Rule(DbccTraceStatusArguments)
                .CanBe(Parens(Optional(DbccTraceNumbers)))
                .Or(Parens(Optional(DbccTraceNumbers, ","), "-", number));
            gb.Rule(DbccStatement).CanBe("DBCC", "TRACESTATUS", DbccTraceStatusArguments, Optional("WITH", "NO_INFOMSGS"));

            gb.Rule(DbccStatement)
                .CanBe("DBCC", "TRACEON", Parens(DbccTraceNumbers, Optional(",", "-", number)))
                .Or("DBCC", "TRACEON", Parens(DbccTraceNumbers, Optional(",", "-", number)), "WITH", "NO_INFOMSGS");

            gb.Rule(DbccFreeProcCacheTarget)
                .CanBe(StrictIdentifierTerm)
                .Or(stringLiteral)
                .Or(UnicodeStringLiteral)
                .Or(number)
                .Or(gb.Rule(VariableReference));
            gb.Rule(DbccStatement)
                .CanBe("DBCC", "FREEPROCCACHE", Optional(Parens(DbccFreeProcCacheTarget)))
                .Or("DBCC", "FREEPROCCACHE", Optional(Parens(DbccFreeProcCacheTarget)), "WITH", "NO_INFOMSGS");

            gb.Rule(DbccShrinkFileTarget)
                .CanBe(StrictIdentifierTerm)
                .Or(stringLiteral)
                .Or(UnicodeStringLiteral)
                .Or(number);
            gb.Rule(DbccShrinkFileArguments)
                .CanBe(DbccShrinkFileTarget, Optional(",", number))
                .Or(DbccShrinkFileTarget, ",", Choice("EMPTYFILE", "NOTRUNCATE", "TRUNCATEONLY"))
                .Or(DbccShrinkFileTarget, ",", number, ",", Choice("NOTRUNCATE", "TRUNCATEONLY"));
            gb.Rule(DbccShrinkWaitOption).CanBe(
                "WAIT_AT_LOW_PRIORITY", Optional(Parens("ABORT_AFTER_WAIT", "=", Choice("SELF", "BLOCKERS"))));
            gb.Rule(DbccStatement).CanBe(
                "DBCC", "SHRINKFILE", Parens(DbccShrinkFileArguments),
                Choice(
                    Optional("WITH", "NO_INFOMSGS"),
                    Seq("WITH", DbccShrinkWaitOption, Optional(",", "NO_INFOMSGS"))));

            // These internal/undocumented commands are intentionally not treated as documented SQL Server syntax.
            gb.Rule(DbccLegacyCommand).CanBe(Choice("LOGINFO", "PAGE", "WRITEPAGE"));
            if (context.HasFeature(MsSqlDialectFeatures.SynapseExtensions))
            {
                gb.Rule(DbccLegacyCommand).CanBe("PDW_SHOWSPACEUSED");
            }

            gb.Rule(DbccStatement)
                .CanBe("DBCC", DbccLegacyCommand, Optional(Parens(DbccParamList)))
                .Or("DBCC", DbccLegacyCommand, Optional(Parens(DbccParamList)), "WITH", DbccOptionList);
            gb.Rule(DbccParamList).Repeat(SeparatedBy(",", DbccParam));
            gb.Rule(DbccParam).CanBe(Expression);
            gb.Rule(DbccOptionList).Repeat(SeparatedBy(",", DbccOption));
            gb.Rule(DbccOption).CanBe(DbccOptionName, Optional("=", DbccOptionValue));
            gb.Rule(DbccOptionName)
                .CanBe(Choice("NO_INFOMSGS", "ALL_ERRORMSGS", "MAXDOP", "TABLERESULTS"));

            gb.Rule(DropProcStatement)
                .CanBe("DROP", Choice("PROC", "PROCEDURE"), QualifiedName)
                .Or("DROP", Choice("PROC", "PROCEDURE"), DropIfExistsClause, QualifiedName)
                .Or("DROP", "FUNCTION", Optional(DropIfExistsClause), QualifiedName);
            gb.Rule(DropIfExistsClause).CanBe("IF", "EXISTS");

            gb.Rule(DropTableStatement).CanBe("DROP", "TABLE", Optional(DropIfExistsClause), DropTableTargetList);
            gb.Rule(DropTableTargetList).Repeat(SeparatedBy(",", QualifiedName));

            gb.Rule(DropViewStatement).CanBe("DROP", "VIEW", Optional(DropIfExistsClause), DropViewTargetList);
            gb.Rule(DropViewTargetList).Repeat(SeparatedBy(",", QualifiedName));

            gb.Rule(DropIndexStatement).CanBe("DROP", "INDEX", Optional(DropIfExistsClause), DropIndexSpecList);
            gb.Rule(DropIndexSpecList).Repeat(SeparatedBy(",", DropIndexSpec));
            gb.Rule(DropIndexSpec)
                .CanBe(QualifiedName, "ON", QualifiedName, Optional("WITH", Parens(DropIndexOptionList)))
                .Or(QualifiedName, ".", StrictIdentifierTerm);
            gb.Rule(DropIndexOptionList).Repeat(SeparatedBy(",", DropIndexOption));
            gb.Rule(DropIndexOption).OneOf(
                ["MAXDOP", "=", Expression], ["ONLINE", "=", "ON"], ["ONLINE", "=", "OFF"],
                ["MOVE", "TO", DropMoveToTarget],
                ["MOVE", "TO", DropMoveToTarget, "FILESTREAM_ON", DropFileStreamTarget],
                ["FILESTREAM_ON", DropFileStreamTarget]);
            gb.Rule(DropMoveToTarget).OneOf([QualifiedName], [QualifiedName, Parens(AdminIdentifierTerm)]);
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
                .CanBe("NAME");
            gb.Rule(StatisticsIdentifierList).Repeat(SeparatedBy(",", StatisticsIdentifierTerm));

            gb.Rule(TruncateStatement).CanBe("TRUNCATE", "TABLE", QualifiedName);

            gb.Rule(CreateTableAsSelectStatement).CanBe(
                "CREATE", "TABLE", QualifiedName, Optional("WITH", Parens(CreateTableOptionList)), "AS",
                QueryExpression);

            gb.Rule(AlterDatabaseTarget)
                .CanBe(StrictIdentifierTerm)
                .CanBe("CURRENT");
            gb.Rule(AlterDatabaseStatement)
                .CanBe("ALTER", "DATABASE", AlterDatabaseTarget, "SET", AlterDatabaseSetOption)
                .Or("ALTER", "DATABASE", "SCOPED", "CONFIGURATION", "CLEAR", StrictIdentifierTerm)
                .Or("ALTER", "DATABASE", "SCOPED", "CONFIGURATION", "SET", StrictIdentifierTerm, "=", Expression);
            gb.Rule(AlterDatabaseSetOnOffOption).CanBe(KeywordChoice("""
                ALLOW_SNAPSHOT_ISOLATION AUTO_CREATE_STATISTICS AUTO_UPDATE_STATISTICS
                AUTO_UPDATE_STATISTICS_ASYNC ANSI_NULL_DEFAULT ANSI_NULLS ANSI_PADDING ANSI_WARNINGS
                ARITHABORT AUTO_CLOSE AUTO_SHRINK CONCAT_NULL_YIELDS_NULL CURSOR_CLOSE_ON_COMMIT
                DATE_CORRELATION_OPTIMIZATION DB_CHAINING HONOR_BROKER_PRIORITY QUOTED_IDENTIFIER
                NUMERIC_ROUNDABORT READ_COMMITTED_SNAPSHOT RECURSIVE_TRIGGERS TRUSTWORTHY
                """));
            gb.Rule(AlterDatabaseSetEqualsOnOffOption).CanBe("MEMORY_OPTIMIZED_ELEVATE_TO_SNAPSHOT");
            gb.Rule(AlterDatabaseSetModeOption).CanBe(KeywordChoice("""
                READ_ONLY READ_WRITE SINGLE_USER RESTRICTED_USER MULTI_USER ENABLE_BROKER DISABLE_BROKER
                NEW_BROKER ERROR_BROKER_CONVERSATIONS
                """));
            gb.Rule(AlterDatabaseRecoveryModel).CanBe(Choice("FULL", "SIMPLE", "BULK_LOGGED"));
            gb.Rule(AlterDatabasePageVerifyMode).CanBe(Choice("CHECKSUM", "NONE", "TORN_PAGE_DETECTION"));
            gb.Rule(AlterDatabaseCursorDefaultMode).CanBe(Choice("LOCAL", "GLOBAL"));
            gb.Rule(AlterDatabaseParameterizationMode).CanBe(Choice("SIMPLE", "FORCED"));
            gb.Rule(AlterDatabaseTargetRecoveryUnit).CanBe(Choice("SECONDS", "MINUTES"));
            gb.Rule(AlterDatabaseDelayedDurabilityMode).CanBe(Choice("DISABLED", "ALLOWED", "FORCED"));
            gb.Rule(AlterDatabaseTerminationClause).OneOf(["WITH", "NO_WAIT"], ["WITH", "ROLLBACK", "IMMEDIATE"], ["WITH", "ROLLBACK", "AFTER", Expression]);
            gb.Rule(AlterDatabaseTerminationOpt).CanBe(Optional(AlterDatabaseTerminationClause));

            gb.Rule(AlterDatabaseSetOption).OneOf(
                [AlterDatabaseSetModeOption],
                [AlterDatabaseSetOnOffOption, Choice("ON", "OFF"), AlterDatabaseTerminationOpt],
                [AlterDatabaseSetEqualsOnOffOption, "=", Choice("ON", "OFF")],
                ["COMPATIBILITY_LEVEL", "=", Expression], ["RECOVERY", AlterDatabaseRecoveryModel],
                ["PAGE_VERIFY", AlterDatabasePageVerifyMode], ["CURSOR_DEFAULT", AlterDatabaseCursorDefaultMode],
                ["PARAMETERIZATION", AlterDatabaseParameterizationMode],
                ["TARGET_RECOVERY_TIME", "=", Expression, AlterDatabaseTargetRecoveryUnit],
                ["DELAYED_DURABILITY", "=", AlterDatabaseDelayedDurabilityMode],
                ["QUERY_STORE", "CLEAR", Optional("ALL")], ["QUERY_STORE", "=", Choice("ON", "OFF")],
                ["QUERY_STORE", Optional("=", "ON"), Parens(IndexOptionList)],
                ["QUERY_STORE", "=", "OFF", Parens(IndexOptionList)],
                [Choice("AUTOMATIC_TUNING", "FILESTREAM"), Parens(IndexOptionList)]);

            gb.Rule(CreateLoginStatement).CanBe(
                "CREATE", "LOGIN", StrictIdentifierTerm,
                Choice(
                    Seq("WITH", CreateLoginPasswordSpec, Optional(",", CreateLoginOptionList)),
                    Seq("FROM", "WINDOWS", Optional("WITH", CreateLoginWindowsOptionList)),
                    Seq("FROM", "EXTERNAL", "PROVIDER", Optional("WITH", "OBJECT_ID", "=", stringLiteral)),
                    Seq("FROM", "CERTIFICATE", StrictIdentifierTerm),
                    Seq("FROM", "ASYMMETRIC", "KEY", StrictIdentifierTerm)));
            gb.Rule(CreateLoginPasswordSpec)
                .CanBe("PASSWORD", "=", Expression, Optional("HASHED"))
                .Or("PASSWORD", "=", Expression, Optional("HASHED"), "MUST_CHANGE");
            gb.Rule(CreateLoginOptionList).Repeat(SeparatedBy(",", CreateLoginOption));
            gb.Rule(CreateLoginOption).OneOf(
                ["SID", "=", Expression], [Choice("DEFAULT_DATABASE", "DEFAULT_LANGUAGE"), "=", NamedOptionValue],
                [Choice("CHECK_EXPIRATION", "CHECK_POLICY"), "=", IndexOnOffValue],
                ["CREDENTIAL", "=", NamedOptionValue]);
            gb.Rule(CreateLoginWindowsOptionList).Repeat(SeparatedBy(",", CreateLoginWindowsOption));
            gb.Rule(CreateLoginWindowsOption).CanBe(Choice("DEFAULT_DATABASE", "DEFAULT_LANGUAGE"), "=", NamedOptionValue);

            gb.Rule(CreateUserStatement).CanBe(
                "CREATE", "USER", StrictIdentifierTerm,
                Choice(Seq("FOR", "LOGIN", StrictIdentifierTerm), Seq("WITHOUT", "LOGIN")));

            gb.Rule(CreateStatisticsStatement).CanBe(
                "CREATE", "STATISTICS", StrictIdentifierTerm, "ON", QualifiedName,
                Parens(StatisticsIdentifierList, Optional(")", "WITH", "(", IndexOptionList)));

            gb.Rule(DropTypeStatement).CanBe("DROP", "TYPE", Optional("IF", "EXISTS"), QualifiedName);

            gb.Rule(DropColumnEncryptionKeyStatement).CanBe("DROP", "COLUMN", Choice("ENCRYPTION", "MASTER"), "KEY", StrictIdentifierTerm);

            gb.Rule(RevertStatement).OneOf(["REVERT"], ["REVERT", "WITH", "COOKIE", "=", Expression]);
            gb.Rule(DropEventSessionStatement).CanBe(
                "DROP", "EVENT", "SESSION", StrictIdentifierTerm, "ON", Choice("DATABASE", "SERVER"));

            gb.Rule(CreateTypeStatement).CanBe(
                "CREATE", "TYPE", QualifiedName, Choice(Seq("AS", TableTypeDefinition), Seq("FROM", TypeSpec)));

            gb.Rule(CheckpointStatement).CanBe("CHECKPOINT");
        }
    }
}
