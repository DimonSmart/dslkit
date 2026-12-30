using static DSLKIT.GrammarExamples.MsSql.SqlRule;
using static DSLKIT.Terminals.GrammarPatterns;
namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlSchemaDdlGrammar
    {
        public static void BuildTableAndIndexGrammar(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var forSystemTimeStart = context.ForSystemTimeStartTerminal;

            gb.Rule(SchemaDdlIdentifierTerm).CanBe(Choice(StrictIdentifierTerm, "NAME"));
            gb.Rule(SchemaDdlIdentifierList).Repeat(SeparatedBy(",", SchemaDdlIdentifierTerm));

            gb.Rule(CreateTableFileTableClause).CanBe("AS", "FILETABLE");
            gb.Rule(CreateTableStatement).OneOf(
                ["CREATE", "TABLE", QualifiedName, Parens(CreateTableElementList)],
                ["CREATE", "TABLE", QualifiedName, CreateTableFileTableClause, Optional(CreateIndexFileStreamClause)],
                ["CREATE", "TABLE", QualifiedName, CreateTableFileTableClause, Optional(CreateIndexFileStreamClause), CreateTableOptions],
                ["CREATE", "TABLE", QualifiedName, Parens(CreateTableElementList), CreateTableTailClauseList]);
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                gb.Rule(CreateTableStatement).CanBe(
                    "CREATE", "TABLE", QualifiedName, Parens(CreateTableElementList),
                    Optional(CreateTableTailClauseList), "AS", Choice("EDGE", "NODE"));
            }

            gb.Rule(CreateTableTailClauseList).OneOf(
                [CreateTableOptions, CreateTableOnClauseOpt, CreateTableTextImageClauseOpt, CreateTableFileStreamClauseOpt],
                [CreateTableOnClause, CreateTableTextImageClauseOpt, CreateTableFileStreamClauseOpt],
                [CreateTableTextImageClause, CreateTableFileStreamClauseOpt], [CreateIndexFileStreamClause]);

            gb.Rule(CreateTableOnClauseOpt).CanBe(Optional(CreateTableOnClause));
            gb.Rule(CreateTableTextImageClauseOpt).CanBe(Optional(CreateTableTextImageClause));
            gb.Rule(CreateTableFileStreamClauseOpt).CanBe(Optional(CreateIndexFileStreamClause));

            gb.Rule(CreateTableElementList).Repeat(SeparatedBy(",", CreateTableElement));
            gb.Rule(CreateTableElement).CanBe(
                Choice(CreateTableColumnDefinition, CreateTableComputedColumn, CreateTableColumnSet, CreateTableConstraint, CreateTableTableIndex, CreateTablePeriodClause));

            gb.Rule(CreateTableColumnDefinition).CanBe(SchemaDdlIdentifierTerm, TypeSpec, Optional(CreateTableColumnOptionList));
            gb.Rule(CreateTableColumnOptionList).Repeat(OneOrMore(CreateTableColumnOption));
            gb.Rule(CreateTableColumnOption).OneOf([Optional("NOT"), "NULL"], ["PRIMARY", "KEY"]);
            gb.Rule(CreateTableColumnOption).CanBe(KeywordChoice("UNIQUE SPARSE PERSISTED ROWGUIDCOL COLUMN_SET"));
            gb.Rule(CreateTableColumnOption).OneOf(
                ["FOR", "ALL_SPARSE_COLUMNS"], ["FILESTREAM"], ["DEFAULT", Expression],
                ["IDENTITY", Optional(Parens(Expression, ",", Expression))], ["COLLATE", StrictIdentifierTerm],
                ["GENERATED", "ALWAYS", "AS", Choice("ROW", "TRANSACTION_ID", "SEQUENCE_NUMBER"), Choice("START", "END"), Optional("HIDDEN")],
                ["MASKED", "WITH", Parens(MaskingOptionList)], ["ENCRYPTED", "WITH", Parens(EncryptionOptionList)],
                ["NOT", "FOR", "REPLICATION"], ["CHECK", Parens(SearchCondition)],
                ["REFERENCES", QualifiedName, Optional(Parens(SchemaDdlIdentifierList))],
                ["CONSTRAINT", SchemaDdlIdentifierTerm, CreateTableColumnConstraintBody]);

            gb.Rule(CreateTableComputedColumn).CanBe(SchemaDdlIdentifierTerm, "AS", Expression, Optional(CreateTableColumnOptionList));

            gb.Rule(CreateTableColumnSet).CanBe(SchemaDdlIdentifierTerm, TypeSpec, "COLUMN_SET", "FOR", "ALL_SPARSE_COLUMNS");

            gb.Rule(CreateTableConstraint).CanBe(Optional("CONSTRAINT", SchemaDdlIdentifierTerm), CreateTableTableConstraintBody);

            gb.Rule(CreateTableColumnConstraintBody).OneOf(
                ["PRIMARY", "KEY", Optional(CreateTableColumnKeyClusterType)],
                ["UNIQUE", Optional(CreateTableColumnKeyClusterType)], ["CHECK", Parens(SearchCondition)],
                [Choice(Seq("FOREIGN", "KEY"), Seq()), "REFERENCES", QualifiedName, Optional(Parens(SchemaDdlIdentifierList))],
                ["DEFAULT", Expression]);

            gb.Rule(CreateTableTableConstraintBody).OneOf(
                ["PRIMARY", "KEY", Optional("NONCLUSTERED", "HASH"), Parens(CreateTableKeyColumnList)],
                ["PRIMARY", "KEY", "NONCLUSTERED", "HASH", Parens(CreateTableKeyColumnList), "WITH", Parens(IndexOptionList)],
                ["PRIMARY", "KEY", CreateTableConstraintClusterType, Parens(CreateTableKeyColumnList), Optional("ON", IndexStorageTarget)],
                ["PRIMARY", "KEY", Optional(CreateTableConstraintClusterType), Parens(CreateTableKeyColumnList), "WITH", Parens(IndexOptionList)],
                ["PRIMARY", "KEY", CreateTableConstraintClusterType, Parens(CreateTableKeyColumnList), "WITH", Parens(IndexOptionList), "ON", IndexStorageTarget],
                ["UNIQUE", Optional(CreateTableConstraintClusterType), Parens(CreateTableKeyColumnList)],
                ["UNIQUE", Optional(CreateTableConstraintClusterType), Parens(CreateTableKeyColumnList), "WITH", Parens(IndexOptionList)],
                ["UNIQUE", CreateTableConstraintClusterType, Parens(CreateTableKeyColumnList), "WITH", Parens(IndexOptionList), "ON", IndexStorageTarget],
                ["CHECK", Parens(SearchCondition)],
                ["FOREIGN", "KEY", Parens(SchemaDdlIdentifierList), "REFERENCES", QualifiedName, Optional(Parens(SchemaDdlIdentifierList))],
                ["DEFAULT", Expression, "FOR", SchemaDdlIdentifierTerm],
                ["DEFAULT", Parens(Expression), "FOR", SchemaDdlIdentifierTerm]);

            gb.Rule(CreateTableColumnKeyClusterType).CanBe(Choice("CLUSTERED", "NONCLUSTERED"));

            gb.Rule(CreateTableConstraintClusterType).OneOf(["NONCLUSTERED", "HASH"], ["CLUSTERED"], ["NONCLUSTERED"]);

            gb.Rule(CreateTableClusterType).OneOf(
                ["NONCLUSTERED", "HASH"], ["CLUSTERED", "COLUMNSTORE"], ["NONCLUSTERED", "COLUMNSTORE"],
                ["CLUSTERED"], ["NONCLUSTERED"]);

            gb.Rule(CreateTableKeyColumnList).Repeat(SeparatedBy(",", CreateTableKeyColumn));
            gb.Rule(CreateTableKeyColumn).CanBe(SchemaDdlIdentifierTerm, Optional(Choice("ASC", "DESC")));

            gb.Rule(CreateTableTableIndex).OneOf(
                ["INDEX", SchemaDdlIdentifierTerm, Optional("NONCLUSTERED", "HASH"), Parens(CreateTableKeyColumnList)],
                ["INDEX", SchemaDdlIdentifierTerm, CreateTableClusterType, Parens(CreateTableKeyColumnList)],
                ["INDEX", SchemaDdlIdentifierTerm, Optional("NONCLUSTERED", "HASH"), Parens(CreateTableKeyColumnList), CreateIndexWithClause],
                ["INDEX", SchemaDdlIdentifierTerm, CreateTableClusterType, Parens(CreateTableKeyColumnList), CreateIndexWithClause],
                ["INDEX", SchemaDdlIdentifierTerm, "CLUSTERED", "COLUMNSTORE", Optional(CreateIndexWithClause)]);

            gb.Rule(CreateTablePeriodClause).CanBe(
                "PERIOD", forSystemTimeStart, "SYSTEM_TIME",
                Parens(SchemaDdlIdentifierTerm, ",", SchemaDdlIdentifierTerm));
            gb.Rule(CreateTableOptions).CanBe("WITH", Parens(CreateTableOptionList));
            gb.Rule(CreateTableOptionList).Repeat(SeparatedBy(",", CreateTableOption));
            gb.Rule(CreateTableOption).OneOf(
                ["MEMORY_OPTIMIZED", "=", IndexOnOffValue], ["DURABILITY", "=", CreateTableDurabilityMode],
                [Choice("FILETABLE_DIRECTORY", "FILETABLE_COLLATE_FILENAME"), "=", NamedOptionValue],
                ["CLUSTERED", "COLUMNSTORE", "INDEX"]);
            gb.Rule(CreateTableDurabilityMode).CanBe(Choice("SCHEMA_AND_DATA", "SCHEMA_ONLY"));
            gb.Rule(CreateTableOnClause).CanBe("ON", IndexStorageTarget);
            gb.Rule(CreateTableTextImageClause).CanBe("TEXTIMAGE_ON", IndexStorageTarget);

            gb.Rule(AlterTableStatement).CanBe("ALTER", "TABLE", QualifiedName, AlterTableAction);
            gb.Rule(AlterTableAction).OneOf(
                ["ADD", AlterTableAddItemList], ["ALTER", "COLUMN", AlterTableAlterColumnAction],
                ["DROP", AlterTableDropItemList], ["WITH", AlterTableCheckMode, "ADD", CreateTableConstraint],
                [AlterTableCheckMode, "CONSTRAINT", AlterTableConstraintTarget],
                [Choice("ENABLE", "DISABLE"), "TRIGGER", AlterTableTriggerTarget],
                ["DROP", "PERIOD", forSystemTimeStart, "SYSTEM_TIME"], ["SET", Parens(IndexOptionList)]);
            if (!context.HasFeature(MsSqlDialectFeatures.SnowflakeCompat))
            {
                gb.Rule(AlterTableAddItem).CanBe(CreateTablePeriodClause);
                gb.Rule(CreateTableOption).CanBe(SystemVersioningOption);
                gb.Rule(AlterTableAction).CanBe("SET", Parens(SystemVersioningOption));
                gb.Rule(SystemVersioningOption).OneOf(
                    ["SYSTEM_VERSIONING", "=", "OFF"],
                    ["SYSTEM_VERSIONING", "=", "ON", Optional(Parens(SystemVersioningDetailList))]);
                gb.Rule(SystemVersioningDetailList).Repeat(SeparatedBy(",", SystemVersioningDetail));
                gb.Rule(SystemVersioningDetail).OneOf(
                    ["HISTORY_TABLE", "=", QualifiedName],
                    ["DATA_CONSISTENCY_CHECK", "=", IndexOnOffValue],
                    ["HISTORY_RETENTION_PERIOD", "=", "INFINITE"],
                    ["HISTORY_RETENTION_PERIOD", "=", context.NumberTerminal,
                        KeywordChoice("DAY DAYS WEEK WEEKS MONTH MONTHS YEAR YEARS")]);
            }
            else
            {
                gb.Rule(AlterTableAction).CanBe("ADD", CreateTablePeriodClause);
            }
            gb.Rule(AlterTableAddItemList).Repeat(SeparatedBy(",", AlterTableAddItem));
            gb.Rule(AlterTableAddItem).CanBe(
                Choice(CreateTableColumnDefinition, CreateTableConstraint, CreateTableTableIndex, CreateTableComputedColumn));
            gb.Rule(AlterTableAlterColumnAction)
                .CanBe(SchemaDdlIdentifierTerm, TypeSpec, Optional(AlterTableColumnOptionList))
                .Or(SchemaDdlIdentifierTerm, Choice("ADD", "DROP"), AlterTableColumnOptionList);
            gb.Rule(AlterTableColumnOptionList).Repeat(OneOrMore(AlterTableColumnOption));
            gb.Rule(AlterTableColumnOption).CanBe(CreateTableColumnOption);
            gb.Rule(AlterTableDropItemList).Repeat(SeparatedBy(",", AlterTableDropItem));
            gb.Rule(AlterTableDropItem).OneOf(
                [Choice("COLUMN", "CONSTRAINT"), SchemaDdlIdentifierTerm], ["CONSTRAINT", "ALL"]);
            gb.Rule(AlterTableCheckMode).CanBe(Choice("CHECK", "NOCHECK"));
            gb.Rule(AlterTableConstraintTarget).CanBe(Choice(SchemaDdlIdentifierTerm, "ALL"));
            gb.Rule(AlterTableTriggerTarget).CanBe(Choice(SchemaDdlIdentifierTerm, "ALL"));

            gb.Rule(CreateKeyListIndexHead).CanBe(
                "CREATE",
                Choice(
                    Optional("UNIQUE"),
                    Choice("CLUSTERED", "NONCLUSTERED"),
                    Seq("UNIQUE", Choice("CLUSTERED", "NONCLUSTERED")),
                    Seq("NONCLUSTERED", "COLUMNSTORE")),
                "INDEX", SchemaDdlIdentifierTerm);
            gb.Rule(CreateKeylessIndexHead).CanBe("CREATE", "CLUSTERED", "COLUMNSTORE", "INDEX", SchemaDdlIdentifierTerm);
            gb.Rule(CreateIndexStatement).CanBe(
                Choice(
                    Seq(CreateKeyListIndexHead, "ON", QualifiedName, Parens(CreateIndexKeyList)),
                    Seq(CreateKeylessIndexHead, "ON", QualifiedName)),
                Optional(CreateIndexTailClauseList));

            gb.Rule(CreateIndexKeyList).Repeat(SeparatedBy(",", CreateIndexKeyItem));
            gb.Rule(CreateIndexKeyItem).CanBe(SchemaDdlIdentifierTerm, Optional(Choice("ASC", "DESC")));

            gb.Rule(CreateIndexTailClauseList).OneOf(
                [CreateIndexIncludeClause, CreateIndexWhereClauseOpt, CreateIndexWithClauseOpt, CreateIndexStorageClauseOpt, CreateIndexFileStreamClauseOpt],
                [CreateIndexWhereClause, CreateIndexWithClauseOpt, CreateIndexStorageClauseOpt, CreateIndexFileStreamClauseOpt],
                [CreateIndexWithClause, CreateIndexStorageClauseOpt, CreateIndexFileStreamClauseOpt],
                [CreateIndexStorageClause, CreateIndexFileStreamClauseOpt], [CreateIndexFileStreamClause]);

            gb.Rule(CreateIndexWhereClauseOpt).CanBe(Optional(CreateIndexWhereClause));
            gb.Rule(CreateIndexWithClauseOpt).CanBe(Optional(CreateIndexWithClause));
            gb.Rule(CreateIndexStorageClauseOpt).CanBe(Optional(CreateIndexStorageClause));
            gb.Rule(CreateIndexFileStreamClauseOpt).CanBe(Optional(CreateIndexFileStreamClause));

            gb.Rule(CreateIndexIncludeClause).CanBe("INCLUDE", Parens(CreateIndexIncludeList));
            gb.Rule(CreateIndexIncludeList).Repeat(SeparatedBy(",", SchemaDdlIdentifierTerm));
            gb.Rule(CreateIndexWhereClause).CanBe("WHERE", SearchCondition);
            gb.Rule(CreateIndexWithClause).CanBe("WITH", Parens(IndexOptionList));
            gb.Rule(CreateIndexStorageClause).CanBe("ON", IndexStorageTarget);
            gb.Rule(CreateIndexFileStreamClause).CanBe("FILESTREAM_ON", IndexFileStreamTarget);

            gb.Rule(IndexStorageTarget).CanBe(QualifiedName, Optional(Parens(SchemaDdlIdentifierTerm)));
            gb.Rule(IndexFileStreamTarget).OneOf([QualifiedName], ["NULL"], [QualifiedName, Parens(SchemaDdlIdentifierTerm)]);

            gb.Rule(IndexOptionList).Repeat(SeparatedBy(",", IndexOption));
            gb.Rule(IndexOptionList).CanBe(IndexOptionList, ",");
            gb.Rule(IndexOption).OneOf(
                [IndexOptionName, "=", IndexOptionValue], [IndexOptionName, Parens(IndexOptionList)],
                [IndexOptionName, "=", IndexOptionValue, "ON", "PARTITIONS", Parens(IndexPartitionList)]);

            gb.Rule(IndexOptionName).CanBe(KeywordChoice("""
                PAD_INDEX FILLFACTOR SORT_IN_TEMPDB IGNORE_DUP_KEY STATISTICS_NORECOMPUTE
                STATISTICS_INCREMENTAL DROP_EXISTING ONLINE ALLOW_ROW_LOCKS ALLOW_PAGE_LOCKS
                OPTIMIZE_FOR_SEQUENTIAL_KEY MAXDOP MAX_DURATION DATA_COMPRESSION XML_COMPRESSION
                COMPRESSION_DELAY WAIT_AT_LOW_PRIORITY ABORT_AFTER_WAIT BUCKET_COUNT
                COMPRESS_ALL_ROW_GROUPS LOB_COMPACTION RESUMABLE
                """));

            gb.Rule(IndexOptionValue).CanBe(Choice(Expression, IndexOnOffValue));
            gb.Rule(IndexOptionValue).CanBe(KeywordChoice("NONE SELF BLOCKERS ROW COLUMNSTORE_ARCHIVE"));
            gb.Rule(IndexOptionValue).OneOf(
                [Expression, "MINUTES"], [Choice(IndexOnOffValue, Seq()), Parens(IndexOptionList)]);
            gb.Rule(IndexOnOffValue).CanBe(Choice("ON", "OFF"));

            gb.Rule(NamedOptionValue).CanBe(Expression);
            gb.Rule(NamedOptionValue).CanBe(Choice("ON", "OFF"));

            gb.Rule(MaskingOptionList).CanBe("FUNCTION", "=", Expression);

            gb.Rule(EncryptionOptionList).CanBe(
                Choice(
                    "COLUMN_ENCRYPTION_KEY",
                    Seq(EncryptionOptionList, ",", Choice("ENCRYPTION_TYPE", "ALGORITHM", "COLUMN_ENCRYPTION_KEY")),
                    Choice("ENCRYPTION_TYPE", "ALGORITHM")),
                "=", NamedOptionValue);

            gb.Rule(IndexPartitionList).Repeat(SeparatedBy(",", IndexPartitionItem));
            gb.Rule(IndexPartitionItem).OneOf([Expression], [Expression, "TO", Expression]);

            gb.Rule(AlterIndexStatement).CanBe("ALTER", "INDEX", AlterIndexTarget, "ON", QualifiedName, AlterIndexAction);
            gb.Rule(AlterIndexTarget).CanBe(Choice(SchemaDdlIdentifierTerm, "ALL"));
            gb.Rule(AlterIndexAction).OneOf(
                ["REBUILD", Optional(AlterIndexRebuildSpec)], ["DISABLE"],
                ["REORGANIZE", Optional(AlterIndexReorganizeSpec)], ["SET", Parens(IndexOptionList)],
                ["RESUME", Optional(AlterIndexResumeSpec)], ["PAUSE"], ["ABORT"]);

            gb.Rule(AlterIndexRebuildSpec)
                .CanBe("WITH", Parens(IndexOptionList))
                .Or("PARTITION", "=", AlterIndexPartitionSelector, Optional("WITH", Parens(IndexOptionList)));
            gb.Rule(AlterIndexReorganizeSpec)
                .CanBe("PARTITION", "=", AlterIndexPartitionSelector)
                .Or(Optional("PARTITION", "=", AlterIndexPartitionSelector), "WITH", Parens(IndexOptionList));
            gb.Rule(AlterIndexResumeSpec).CanBe("WITH", Parens(IndexOptionList));
            gb.Rule(AlterIndexPartitionSelector).CanBe(Choice("ALL", Expression));
        }

        public static void BuildSequenceGrammar(MsSqlGrammarContext context)
        {
            var gb = context.Gb;
            gb.Rule(CreateSequenceStatement).CanBe("CREATE", "SEQUENCE", QualifiedName, Optional(SequenceCreateOptionList));
            gb.Rule(AlterSequenceStatement).CanBe("ALTER", "SEQUENCE", QualifiedName, Optional(SequenceAlterOptionList));
            gb.Rule(DropSequenceStatement).CanBe("DROP", "SEQUENCE", Optional(DropIfExistsClause), DropSequenceTargetList);
            gb.Rule(DropSequenceTargetList).Repeat(SeparatedBy(",", QualifiedName));

            gb.Rule(SequenceCreateOptionList).Repeat(OneOrMore(SequenceCreateOption));
            gb.Rule(SequenceAlterOptionList).Repeat(OneOrMore(SequenceAlterOption));
            gb.Rule(SequenceCreateOption).OneOf(
                ["AS", TypeSpec], ["START", "WITH", SequenceNumber], [SequenceCommonOption]);
            gb.Rule(SequenceAlterOption).OneOf(
                ["RESTART", Optional("WITH", SequenceNumber)], [SequenceCommonOption]);
            gb.Rule(SequenceCommonOption).OneOf(
                ["INCREMENT", "BY", SequenceNumber],
                ["MINVALUE", SequenceNumber], ["MAXVALUE", SequenceNumber],
                ["NO", Choice("MINVALUE", "MAXVALUE", "CYCLE", "CACHE")],
                ["CYCLE"], ["CACHE", Optional(context.NumberTerminal)]);
            gb.Rule(SequenceNumber).CanBe(Optional(Choice("+", "-")), context.NumberTerminal);
        }

        public static void BuildDatabaseGrammar(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(CreateDatabaseStatement).CanBe("CREATE", "DATABASE", StrictIdentifierTerm, Optional(CreateDatabaseClauseList));
            gb.Rule(CreateDatabaseClauseList).OneOf(
                [CreateDatabaseContainmentClause, CreateDatabaseOnClauseOpt, CreateDatabaseCollateClauseOpt, CreateDatabaseWithClauseOpt],
                [CreateDatabaseOnClause, CreateDatabaseCollateClauseOpt, CreateDatabaseWithClauseOpt],
                [CreateDatabaseCollateClause, CreateDatabaseWithClauseOpt], [CreateDatabaseWithClause]);
            gb.Rule(CreateDatabaseOnClauseOpt).CanBe(Optional(CreateDatabaseOnClause));
            gb.Rule(CreateDatabaseCollateClauseOpt).CanBe(Optional(CreateDatabaseCollateClause));
            gb.Rule(CreateDatabaseWithClauseOpt).CanBe(Optional(CreateDatabaseWithClause));

            gb.Rule(CreateDatabaseContainmentClause).CanBe("CONTAINMENT", "=", Choice("NONE", "PARTIAL"));

            gb.Rule(CreateDatabaseOnClause).CanBe("ON", Optional("PRIMARY"), CreateDatabaseOnFilespecSequence);
            gb.Rule(CreateDatabaseOnFilespecSequence).CanBe(
                CreateDatabaseFilespec,
                Optional(
                    ",",
                    Choice(CreateDatabaseOnFilespecSequence, CreateDatabaseFilegroup, Seq("LOG", "ON", CreateDatabaseFilespecList))));

            gb.Rule(CreateDatabaseFilespecList).Repeat(SeparatedBy(",", CreateDatabaseFilespec));

            gb.Rule(CreateDatabaseFilegroup).CanBe(
                "FILEGROUP", StrictIdentifierTerm,
                Choice(
                    Optional("DEFAULT"),
                    Seq("CONTAINS", "FILESTREAM", Optional("DEFAULT")),
                    Seq("CONTAINS", "MEMORY_OPTIMIZED_DATA")),
                CreateDatabaseOnFilespecSequence);

            gb.Rule(CreateDatabaseCollateClause).CanBe("COLLATE", StrictIdentifierTerm);

            gb.Rule(CreateDatabaseWithClause).CanBe("WITH", CreateDatabaseOptionList);
            gb.Rule(CreateDatabaseOptionList).Repeat(SeparatedBy(",", CreateDatabaseOption));

            gb.Rule(CreateDatabaseOption).OneOf(
                ["FILESTREAM", Parens(CreateDatabaseFilestreamOptionList)],
                [Choice("DEFAULT_FULLTEXT_LANGUAGE", "DEFAULT_LANGUAGE"), "=", CreateDatabaseOptionValue],
                [Choice("NESTED_TRIGGERS", "TRANSFORM_NOISE_WORDS"), "=", CreateDatabaseOnOffValue],
                ["TWO_DIGIT_YEAR_CUTOFF", "=", number], ["DB_CHAINING", Optional("="), CreateDatabaseOnOffValue],
                ["TRUSTWORTHY", Optional("="), CreateDatabaseOnOffValue], ["LEDGER", "=", CreateDatabaseOnOffValue],
                ["PERSISTENT_LOG_BUFFER", "=", "ON", Parens("DIRECTORY_NAME", "=", stringLiteral)]);

            gb.Rule(CreateDatabaseOptionValue).CanBe(Choice(number, StrictIdentifierTerm, stringLiteral));

            gb.Rule(CreateDatabaseOnOffValue).CanBe(Choice("ON", "OFF"));

            gb.Rule(CreateDatabaseFilestreamOptionList).Repeat(SeparatedBy(",", CreateDatabaseFilestreamOption));
            gb.Rule(CreateDatabaseFilestreamOption)
                .CanBe("NON_TRANSACTED_ACCESS", "=", CreateDatabaseNonTransactedAccessValue)
                .Or("DIRECTORY_NAME", "=", stringLiteral);
            gb.Rule(CreateDatabaseNonTransactedAccessValue).CanBe(Choice("OFF", "READ_ONLY", "FULL"));

            gb.Rule(CreateDatabaseFilespec).CanBe(
                Parens("NAME", "=", CreateDatabaseFileName, ",", "FILENAME", "=", stringLiteral, Optional(",", CreateDatabaseFilespecOptionList)));

            gb.Rule(CreateDatabaseFileName).CanBe(Choice(StrictIdentifierTerm, stringLiteral));

            gb.Rule(CreateDatabaseFilespecOptionList).Repeat(SeparatedBy(",", CreateDatabaseFilespecOption));
            gb.Rule(CreateDatabaseFilespecOption).OneOf(
                ["SIZE", "=", CreateDatabaseSizeSpec], ["MAXSIZE", "=", CreateDatabaseMaxSizeSpec],
                ["FILEGROWTH", "=", CreateDatabaseGrowthSpec]);

            gb.Rule(CreateDatabaseSizeSpec).OneOf([number, Optional(CreateDatabaseSizeUnit)], [number, StrictIdentifierTerm]);

            gb.Rule(CreateDatabaseMaxSizeSpec).OneOf(
                ["UNLIMITED"], [number, Optional(CreateDatabaseSizeUnit)], [number, StrictIdentifierTerm]);

            gb.Rule(CreateDatabaseGrowthSpec).OneOf(
                [number, Optional(CreateDatabaseGrowthUnit)], [number, StrictIdentifierTerm]);

            gb.Rule(CreateDatabaseSizeUnit).CanBe(KeywordChoice("KB MB GB TB"));

            gb.Rule(CreateDatabaseGrowthUnit).CanBe(Choice(CreateDatabaseSizeUnit, "%"));
        }
    }
}
