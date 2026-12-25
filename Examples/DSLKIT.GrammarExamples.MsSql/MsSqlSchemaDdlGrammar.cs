using static DSLKIT.GrammarExamples.MsSql.SqlRules;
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

            gb.Rule(SchemaDdlIdentifierTerm)
                .CanBe(StrictIdentifierTerm)
                .OneOf("NAME");
            gb.Rule(SchemaDdlIdentifierList).Repeat(SeparatedBy(",", SchemaDdlIdentifierTerm));

            gb.Rule(CreateTableFileTableClause).CanBe("AS", "FILETABLE");
            gb.Rule(CreateTableStatement)
                .CanBe("CREATE", "TABLE", QualifiedName, "(", CreateTableElementList, ")")
                .Or("CREATE", "TABLE", QualifiedName, CreateTableFileTableClause, Optional(CreateIndexFileStreamClause))
                .Or(
                    "CREATE", "TABLE", QualifiedName, CreateTableFileTableClause, Optional(CreateIndexFileStreamClause),
                    CreateTableOptions)
                .Or("CREATE", "TABLE", QualifiedName, "(", CreateTableElementList, ")", CreateTableTailClauseList);
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                gb.Rule(CreateTableStatement)
                    .CanBe("CREATE", "TABLE", QualifiedName, "(", CreateTableElementList, ")", "AS", Choice("EDGE", "NODE"))
                    .Or(
                        "CREATE", "TABLE", QualifiedName, "(", CreateTableElementList, ")", CreateTableTailClauseList, "AS",
                        Choice("EDGE", "NODE"));
            }

            gb.Rule(CreateTableTailClauseList)
                .CanBe(
                    CreateTablePeriodClause,
                    CreateTableOptionsOpt,
                    CreateTableOnClauseOpt,
                    CreateTableTextImageClauseOpt,
                    CreateTableFileStreamClauseOpt)
                .Or(
                    CreateTableOptions,
                    CreateTableOnClauseOpt,
                    CreateTableTextImageClauseOpt,
                    CreateTableFileStreamClauseOpt)
                .Or(
                    CreateTableOnClause,
                    CreateTableTextImageClauseOpt,
                    CreateTableFileStreamClauseOpt)
                .Or(CreateTableTextImageClause, CreateTableFileStreamClauseOpt)
                .Or(CreateIndexFileStreamClause);
            gb.Rule(CreateTablePeriodClauseOpt).CanBe(Optional(CreateTablePeriodClause));
            gb.Rule(CreateTableOptionsOpt).CanBe(Optional(CreateTableOptions));
            gb.Rule(CreateTableOnClauseOpt).CanBe(Optional(CreateTableOnClause));
            gb.Rule(CreateTableTextImageClauseOpt).CanBe(Optional(CreateTableTextImageClause));
            gb.Rule(CreateTableFileStreamClauseOpt).CanBe(Optional(CreateIndexFileStreamClause));

            gb.Rule(CreateTableElementList).Repeat(SeparatedBy(",", CreateTableElement));
            gb.Rule(CreateTableElement)
                .CanBe(CreateTableColumnDefinition)
                .Or(CreateTableComputedColumn)
                .Or(CreateTableColumnSet)
                .Or(CreateTableConstraint)
                .Or(CreateTableTableIndex);

            gb.Rule(CreateTableColumnDefinition).CanBe(SchemaDdlIdentifierTerm, TypeSpec, Optional(CreateTableColumnOptionList));
            gb.Rule(CreateTableColumnOptionList).Repeat(OneOrMore(CreateTableColumnOption));
            gb.Rule(CreateTableColumnOption)
                .CanBe(Optional("NOT"), "NULL")
                .Or("PRIMARY", "KEY");
            gb.Rule(CreateTableColumnOption).OneOf("UNIQUE", "SPARSE", "PERSISTED", "ROWGUIDCOL", "COLUMN_SET");
            gb.Rule(CreateTableColumnOption)
                .CanBe("FOR", "ALL_SPARSE_COLUMNS")
                .Or("FILESTREAM")
                .Or("DEFAULT", Expression)
                .Or("IDENTITY", Optional("(", Expression, ",", Expression, ")"))
                .Or("COLLATE", StrictIdentifierTerm)
                .Or(
                    "GENERATED", "ALWAYS", "AS",
                    Choice("ROW", "TRANSACTION_ID", "SEQUENCE_NUMBER"),
                    Choice("START", "END"),
                    Optional("HIDDEN"))
                .Or("MASKED", "WITH", "(", MaskingOptionList, ")")
                .Or("ENCRYPTED", "WITH", "(", EncryptionOptionList, ")")
                .Or("NOT", "FOR", "REPLICATION")
                .Or("CHECK", "(", SearchCondition, ")")
                .Or("REFERENCES", QualifiedName, Optional("(", SchemaDdlIdentifierList, ")"))
                .Or("CONSTRAINT", SchemaDdlIdentifierTerm, CreateTableColumnConstraintBody);

            gb.Rule(CreateTableComputedColumn).CanBe(SchemaDdlIdentifierTerm, "AS", Expression, Optional(CreateTableColumnOptionList));

            gb.Rule(CreateTableColumnSet).CanBe(SchemaDdlIdentifierTerm, TypeSpec, "COLUMN_SET", "FOR", "ALL_SPARSE_COLUMNS");

            gb.Rule(CreateTableConstraint).CanBe(Optional("CONSTRAINT", SchemaDdlIdentifierTerm), CreateTableTableConstraintBody);

            gb.Rule(CreateTableColumnConstraintBody)
                .CanBe("PRIMARY", "KEY", Optional(CreateTableColumnKeyClusterType))
                .Or("UNIQUE", Optional(CreateTableColumnKeyClusterType))
                .Or("CHECK", "(", SearchCondition, ")")
                .Or(
                    "FOREIGN", "KEY", "REFERENCES", QualifiedName, Optional("(", SchemaDdlIdentifierList, ")"))
                .Or("REFERENCES", QualifiedName, Optional("(", SchemaDdlIdentifierList, ")"))
                .Or("DEFAULT", Expression);

            gb.Rule(CreateTableTableConstraintBody)
                .CanBe("PRIMARY", "KEY", Optional("NONCLUSTERED", "HASH"), "(", CreateTableKeyColumnList, ")")
                .Or("PRIMARY", "KEY", "NONCLUSTERED", "HASH", "(", CreateTableKeyColumnList, ")", "WITH", "(", IndexOptionList, ")")
                .Or(
                    "PRIMARY", "KEY", CreateTableConstraintClusterType, "(", CreateTableKeyColumnList, ")",
                    Optional("ON", IndexStorageTarget))
                .Or(
                    "PRIMARY", "KEY", Optional(CreateTableConstraintClusterType), "(", CreateTableKeyColumnList, ")",
                    "WITH", "(", IndexOptionList, ")")
                .Or("PRIMARY", "KEY", CreateTableConstraintClusterType, "(", CreateTableKeyColumnList, ")", "WITH", "(", IndexOptionList, ")", "ON", IndexStorageTarget)
                .Or("UNIQUE", Optional(CreateTableConstraintClusterType), "(", CreateTableKeyColumnList, ")")
                .Or(
                    "UNIQUE", Optional(CreateTableConstraintClusterType), "(", CreateTableKeyColumnList, ")", "WITH",
                    "(", IndexOptionList, ")")
                .Or("UNIQUE", CreateTableConstraintClusterType, "(", CreateTableKeyColumnList, ")", "WITH", "(", IndexOptionList, ")", "ON", IndexStorageTarget)
                .Or("CHECK", "(", SearchCondition, ")")
                .Or(
                    "FOREIGN", "KEY", "(", SchemaDdlIdentifierList, ")", "REFERENCES", QualifiedName,
                    Optional("(", SchemaDdlIdentifierList, ")"))
                .Or("DEFAULT", Expression, "FOR", SchemaDdlIdentifierTerm)
                .Or("DEFAULT", "(", Expression, ")", "FOR", SchemaDdlIdentifierTerm);

            gb.Rule(CreateTableColumnKeyClusterType)
                .CanBe("CLUSTERED")
                .Or("NONCLUSTERED");

            gb.Rule(CreateTableConstraintClusterType)
                .CanBe("NONCLUSTERED", "HASH")
                .Or("CLUSTERED")
                .Or("NONCLUSTERED");

            gb.Rule(CreateTableClusterType)
                .CanBe("NONCLUSTERED", "HASH")
                .Or("CLUSTERED", "COLUMNSTORE")
                .Or("NONCLUSTERED", "COLUMNSTORE")
                .Or("CLUSTERED")
                .Or("NONCLUSTERED");

            gb.Rule(CreateTableKeyColumnList).Repeat(SeparatedBy(",", CreateTableKeyColumn));
            gb.Rule(CreateTableKeyColumn)
                .CanBe(SchemaDdlIdentifierTerm, Optional("ASC"))
                .Or(SchemaDdlIdentifierTerm, "DESC");

            gb.Rule(CreateTableTableIndex)
                .CanBe(
                    "INDEX", SchemaDdlIdentifierTerm, Optional("NONCLUSTERED", "HASH"), "(", CreateTableKeyColumnList,
                    ")")
                .Or("INDEX", SchemaDdlIdentifierTerm, CreateTableClusterType, "(", CreateTableKeyColumnList, ")")
                .Or(
                    "INDEX", SchemaDdlIdentifierTerm, Optional("NONCLUSTERED", "HASH"), "(", CreateTableKeyColumnList,
                    ")", CreateIndexWithClause)
                .Or("INDEX", SchemaDdlIdentifierTerm, CreateTableClusterType, "(", CreateTableKeyColumnList, ")", CreateIndexWithClause)
                .Or("INDEX", SchemaDdlIdentifierTerm, "CLUSTERED", "COLUMNSTORE", Optional(CreateIndexWithClause));

            gb.Rule(CreateTablePeriodClause).CanBe("PERIOD", forSystemTimeStart, "SYSTEM_TIME", "(", SchemaDdlIdentifierTerm, ",", SchemaDdlIdentifierTerm, ")");
            gb.Rule(CreateTableOptions).CanBe("WITH", "(", CreateTableOptionList, ")");
            gb.Rule(CreateTableOptionList).Repeat(SeparatedBy(",", CreateTableOption));
            gb.Rule(CreateTableOption)
                .CanBe("MEMORY_OPTIMIZED", "=", IndexOnOffValue)
                .Or("DURABILITY", "=", CreateTableDurabilityMode)
                .Or(Choice("FILETABLE_DIRECTORY", "FILETABLE_COLLATE_FILENAME"), "=", NamedOptionValue)
                .Or("CLUSTERED", "COLUMNSTORE", "INDEX");
            gb.Rule(CreateTableDurabilityMode).OneOf("SCHEMA_AND_DATA", "SCHEMA_ONLY");
            gb.Rule(CreateTableOnClause).CanBe("ON", IndexStorageTarget);
            gb.Rule(CreateTableTextImageClause).CanBe("TEXTIMAGE_ON", IndexStorageTarget);

            gb.Rule(AlterTableStatement).CanBe("ALTER", "TABLE", QualifiedName, AlterTableAction);
            gb.Rule(AlterTableAction)
                .CanBe("ADD", AlterTableAddItemList)
                .Or("ALTER", "COLUMN", AlterTableAlterColumnAction)
                .Or("DROP", AlterTableDropItemList)
                .Or("WITH", AlterTableCheckMode, "ADD", CreateTableConstraint)
                .Or(AlterTableCheckMode, "CONSTRAINT", AlterTableConstraintTarget)
                .Or(Choice("ENABLE", "DISABLE"), "TRIGGER", AlterTableTriggerTarget)
                .Or("ADD", CreateTablePeriodClause)
                .Or("DROP", "PERIOD", forSystemTimeStart, "SYSTEM_TIME")
                .Or("SET", "(", IndexOptionList, ")");
            gb.Rule(AlterTableAddItemList).Repeat(SeparatedBy(",", AlterTableAddItem));
            gb.Rule(AlterTableAddItem)
                .CanBe(CreateTableColumnDefinition)
                .Or(CreateTableConstraint)
                .Or(CreateTableTableIndex)
                .Or(CreateTableComputedColumn);
            gb.Rule(AlterTableAlterColumnAction)
                .CanBe(SchemaDdlIdentifierTerm, TypeSpec, Optional(AlterTableColumnOptionList))
                .Or(SchemaDdlIdentifierTerm, Choice("ADD", "DROP"), AlterTableColumnOptionList);
            gb.Rule(AlterTableColumnOptionList).Repeat(OneOrMore(AlterTableColumnOption));
            gb.Rule(AlterTableColumnOption).CanBe(CreateTableColumnOption);
            gb.Rule(AlterTableDropItemList).Repeat(SeparatedBy(",", AlterTableDropItem));
            gb.Rule(AlterTableDropItem)
                .CanBe(Choice("COLUMN", "CONSTRAINT"), SchemaDdlIdentifierTerm)
                .Or("CONSTRAINT", "ALL");
            gb.Rule(AlterTableCheckMode).OneOf("CHECK", "NOCHECK");
            gb.Rule(AlterTableConstraintTarget)
                .CanBe(SchemaDdlIdentifierTerm)
                .OneOf("ALL");
            gb.Rule(AlterTableTriggerTarget)
                .CanBe(SchemaDdlIdentifierTerm)
                .OneOf("ALL");

            gb.Rule(CreateKeyListIndexHead)
                .CanBe("CREATE", Optional("UNIQUE"), "INDEX", SchemaDdlIdentifierTerm)
                .Or("CREATE", Choice("CLUSTERED", "NONCLUSTERED"), "INDEX", SchemaDdlIdentifierTerm)
                .Or("CREATE", "UNIQUE", Choice("CLUSTERED", "NONCLUSTERED"), "INDEX", SchemaDdlIdentifierTerm)
                .Or("CREATE", "NONCLUSTERED", "COLUMNSTORE", "INDEX", SchemaDdlIdentifierTerm);
            gb.Rule(CreateKeylessIndexHead).CanBe("CREATE", "CLUSTERED", "COLUMNSTORE", "INDEX", SchemaDdlIdentifierTerm);
            gb.Rule(CreateIndexStatement)
                .CanBe(
                    CreateKeyListIndexHead, "ON", QualifiedName, "(", CreateIndexKeyList, ")",
                    Optional(CreateIndexTailClauseList))
                .Or(CreateKeylessIndexHead, "ON", QualifiedName, Optional(CreateIndexTailClauseList));

            gb.Rule(CreateIndexKeyList).Repeat(SeparatedBy(",", CreateIndexKeyItem));
            gb.Rule(CreateIndexKeyItem)
                .CanBe(SchemaDdlIdentifierTerm, Optional("ASC"))
                .Or(SchemaDdlIdentifierTerm, "DESC");

            gb.Rule(CreateIndexTailClauseList)
                .CanBe(
                    CreateIndexIncludeClause,
                    CreateIndexWhereClauseOpt,
                    CreateIndexWithClauseOpt,
                    CreateIndexStorageClauseOpt,
                    CreateIndexFileStreamClauseOpt)
                .Or(
                    CreateIndexWhereClause,
                    CreateIndexWithClauseOpt,
                    CreateIndexStorageClauseOpt,
                    CreateIndexFileStreamClauseOpt)
                .Or(
                    CreateIndexWithClause,
                    CreateIndexStorageClauseOpt,
                    CreateIndexFileStreamClauseOpt)
                .Or(CreateIndexStorageClause, CreateIndexFileStreamClauseOpt)
                .Or(CreateIndexFileStreamClause);
            gb.Rule(CreateIndexIncludeClauseOpt).CanBe(Optional(CreateIndexIncludeClause));
            gb.Rule(CreateIndexWhereClauseOpt).CanBe(Optional(CreateIndexWhereClause));
            gb.Rule(CreateIndexWithClauseOpt).CanBe(Optional(CreateIndexWithClause));
            gb.Rule(CreateIndexStorageClauseOpt).CanBe(Optional(CreateIndexStorageClause));
            gb.Rule(CreateIndexFileStreamClauseOpt).CanBe(Optional(CreateIndexFileStreamClause));

            gb.Rule(CreateIndexIncludeClause).CanBe("INCLUDE", "(", CreateIndexIncludeList, ")");
            gb.Rule(CreateIndexIncludeList).Repeat(SeparatedBy(",", SchemaDdlIdentifierTerm));
            gb.Rule(CreateIndexWhereClause).CanBe("WHERE", SearchCondition);
            gb.Rule(CreateIndexWithClause).CanBe("WITH", "(", IndexOptionList, ")");
            gb.Rule(CreateIndexStorageClause).CanBe("ON", IndexStorageTarget);
            gb.Rule(CreateIndexFileStreamClause).CanBe("FILESTREAM_ON", IndexFileStreamTarget);

            gb.Rule(IndexStorageTarget).CanBe(QualifiedName, Optional("(", SchemaDdlIdentifierTerm, ")"));
            gb.Rule(IndexFileStreamTarget)
                .CanBe(QualifiedName)
                .Or("NULL")
                .Or(QualifiedName, "(", SchemaDdlIdentifierTerm, ")");

            gb.Rule(IndexOptionList).Repeat(SeparatedBy(",", IndexOption));
            gb.Rule(IndexOptionList).CanBe(IndexOptionList, ",");
            gb.Rule(IndexOption)
                .CanBe(IndexOptionName, "=", IndexOptionValue)
                .Or(IndexOptionName, "(", IndexOptionList, ")")
                .Or(IndexOptionName, "=", IndexOptionValue, "ON", "PARTITIONS", "(", IndexPartitionList, ")");

            gb.Rule(IndexOptionName)
                .CanBe("PAD_INDEX")
                .Or("FILLFACTOR")
                .Or("SORT_IN_TEMPDB")
                .Or("IGNORE_DUP_KEY")
                .Or("STATISTICS_NORECOMPUTE")
                .Or("STATISTICS_INCREMENTAL")
                .Or("DROP_EXISTING")
                .Or("ONLINE")
                .Or("ALLOW_ROW_LOCKS")
                .Or("ALLOW_PAGE_LOCKS")
                .Or("OPTIMIZE_FOR_SEQUENTIAL_KEY")
                .Or("MAXDOP")
                .Or("MAX_DURATION")
                .Or("DATA_COMPRESSION")
                .Or("XML_COMPRESSION")
                .Or("COMPRESSION_DELAY")
                .Or("WAIT_AT_LOW_PRIORITY")
                .Or("ABORT_AFTER_WAIT")
                .Or("BUCKET_COUNT")
                .Or("COMPRESS_ALL_ROW_GROUPS")
                .Or("LOB_COMPACTION")
                .Or("RESUMABLE");

            gb.Rule(IndexOptionValue)
                .CanBe(Expression)
                .Or(IndexOnOffValue);
            gb.Rule(IndexOptionValue).OneOf("NONE", "SELF", "BLOCKERS", "ROW", "COLUMNSTORE_ARCHIVE");
            gb.Rule(IndexOptionValue)
                .CanBe(Expression, "MINUTES")
                .Or(IndexOnOffValue, "(", IndexOptionList, ")")
                .Or("(", IndexOptionList, ")");
            gb.Rule(IndexOnOffValue).OneOf("ON", "OFF");

            gb.Rule(NamedOptionValue).CanBe(Expression);
            gb.Rule(NamedOptionValue).OneOf("ON", "OFF");

            gb.Rule(MaskingOptionList).CanBe("FUNCTION", "=", Expression);

            gb.Rule(EncryptionOptionList)
                .CanBe("COLUMN_ENCRYPTION_KEY", "=", NamedOptionValue)
                .Or(
                    EncryptionOptionList, ",", Choice("ENCRYPTION_TYPE", "ALGORITHM", "COLUMN_ENCRYPTION_KEY"), "=",
                    NamedOptionValue)
                .Or(Choice("ENCRYPTION_TYPE", "ALGORITHM"), "=", NamedOptionValue);

            gb.Rule(IndexPartitionList).Repeat(SeparatedBy(",", IndexPartitionItem));
            gb.Rule(IndexPartitionItem)
                .CanBe(Expression)
                .Or(Expression, "TO", Expression);

            gb.Rule(AlterIndexStatement).CanBe("ALTER", "INDEX", AlterIndexTarget, "ON", QualifiedName, AlterIndexAction);
            gb.Rule(AlterIndexTarget)
                .CanBe(SchemaDdlIdentifierTerm)
                .OneOf("ALL");
            gb.Rule(AlterIndexAction)
                .CanBe("REBUILD")
                .Or("REBUILD", AlterIndexRebuildSpec)
                .Or("DISABLE")
                .Or("REORGANIZE")
                .Or("REORGANIZE", AlterIndexReorganizeSpec)
                .Or("SET", "(", IndexOptionList, ")")
                .Or("RESUME")
                .Or("RESUME", AlterIndexResumeSpec)
                .Or("PAUSE")
                .Or("ABORT");

            gb.Rule(AlterIndexRebuildSpec)
                .CanBe("WITH", "(", IndexOptionList, ")")
                .Or("PARTITION", "=", AlterIndexPartitionSelector, Optional("WITH", "(", IndexOptionList, ")"));
            gb.Rule(AlterIndexReorganizeSpec)
                .CanBe("PARTITION", "=", AlterIndexPartitionSelector)
                .Or(Optional("PARTITION", "=", AlterIndexPartitionSelector), "WITH", "(", IndexOptionList, ")");
            gb.Rule(AlterIndexResumeSpec).CanBe("WITH", "(", IndexOptionList, ")");
            gb.Rule(AlterIndexPartitionSelector).CanBe(Expression);
        }

        public static void BuildDatabaseGrammar(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;

            gb.Rule(CreateDatabaseStatement).CanBe("CREATE", "DATABASE", StrictIdentifierTerm, Optional(CreateDatabaseClauseList));
            gb.Rule(CreateDatabaseClauseList)
                .CanBe(
                    CreateDatabaseContainmentClause,
                    CreateDatabaseOnClauseOpt,
                    CreateDatabaseCollateClauseOpt,
                    CreateDatabaseWithClauseOpt)
                .Or(
                    CreateDatabaseOnClause,
                    CreateDatabaseCollateClauseOpt,
                    CreateDatabaseWithClauseOpt)
                .Or(CreateDatabaseCollateClause, CreateDatabaseWithClauseOpt)
                .Or(CreateDatabaseWithClause);
            gb.Rule(CreateDatabaseOnClauseOpt).CanBe(Optional(CreateDatabaseOnClause));
            gb.Rule(CreateDatabaseCollateClauseOpt).CanBe(Optional(CreateDatabaseCollateClause));
            gb.Rule(CreateDatabaseWithClauseOpt).CanBe(Optional(CreateDatabaseWithClause));

            gb.Rule(CreateDatabaseContainmentClause).CanBe("CONTAINMENT", "=", Choice("NONE", "PARTIAL"));

            gb.Rule(CreateDatabaseOnClause).CanBe("ON", Optional("PRIMARY"), CreateDatabaseOnFilespecSequence);
            gb.Rule(CreateDatabaseOnFilespecSequence)
                .CanBe(CreateDatabaseFilespec)
                .Or(
                    CreateDatabaseFilespec, ",", Choice(CreateDatabaseOnFilespecSequence, CreateDatabaseFilegroup))
                .Or(CreateDatabaseFilespec, ",", "LOG", "ON", CreateDatabaseFilespecList);

            gb.Rule(CreateDatabaseFilespecList).Repeat(SeparatedBy(",", CreateDatabaseFilespec));

            gb.Rule(CreateDatabaseFilegroup)
                .CanBe("FILEGROUP", StrictIdentifierTerm, Optional("DEFAULT"), CreateDatabaseOnFilespecSequence)
                .Or(
                    "FILEGROUP", StrictIdentifierTerm, "CONTAINS", "FILESTREAM", Optional("DEFAULT"),
                    CreateDatabaseOnFilespecSequence)
                .Or("FILEGROUP", StrictIdentifierTerm, "CONTAINS", "MEMORY_OPTIMIZED_DATA", CreateDatabaseOnFilespecSequence);

            gb.Rule(CreateDatabaseCollateClause).CanBe("COLLATE", StrictIdentifierTerm);

            gb.Rule(CreateDatabaseWithClause).CanBe("WITH", CreateDatabaseOptionList);
            gb.Rule(CreateDatabaseOptionList).Repeat(SeparatedBy(",", CreateDatabaseOption));

            gb.Rule(CreateDatabaseOption)
                .CanBe("FILESTREAM", "(", CreateDatabaseFilestreamOptionList, ")")
                .Or(Choice("DEFAULT_FULLTEXT_LANGUAGE", "DEFAULT_LANGUAGE"), "=", CreateDatabaseOptionValue)
                .Or(Choice("NESTED_TRIGGERS", "TRANSFORM_NOISE_WORDS"), "=", CreateDatabaseOnOffValue)
                .Or("TWO_DIGIT_YEAR_CUTOFF", "=", number)
                .Or("DB_CHAINING", Optional("="), CreateDatabaseOnOffValue)
                .Or("TRUSTWORTHY", Optional("="), CreateDatabaseOnOffValue)
                .Or("LEDGER", "=", CreateDatabaseOnOffValue)
                .Or(
                    "PERSISTENT_LOG_BUFFER",
                    "=",
                    "ON",
                    "(",
                    "DIRECTORY_NAME",
                    "=",
                    stringLiteral,
                    ")");

            gb.Rule(CreateDatabaseOptionValue)
                .CanBe(number)
                .Or(StrictIdentifierTerm)
                .Or(stringLiteral);

            gb.Rule(CreateDatabaseOnOffValue).OneOf("ON", "OFF");

            gb.Rule(CreateDatabaseFilestreamOptionList).Repeat(SeparatedBy(",", CreateDatabaseFilestreamOption));
            gb.Rule(CreateDatabaseFilestreamOption)
                .CanBe("NON_TRANSACTED_ACCESS", "=", CreateDatabaseNonTransactedAccessValue)
                .Or("DIRECTORY_NAME", "=", stringLiteral);
            gb.Rule(CreateDatabaseNonTransactedAccessValue).OneOf("OFF", "READ_ONLY", "FULL");

            gb.Rule(CreateDatabaseFilespec)
                .CanBe(
                    "(",
                    "NAME",
                    "=",
                    CreateDatabaseFileName,
                    ",",
                    "FILENAME",
                    "=",
                    stringLiteral,
                    ")")
                .Or(
                    "(",
                    "NAME",
                    "=",
                    CreateDatabaseFileName,
                    ",",
                    "FILENAME",
                    "=",
                    stringLiteral,
                    ",",
                    CreateDatabaseFilespecOptionList,
                    ")");

            gb.Rule(CreateDatabaseFileName)
                .CanBe(StrictIdentifierTerm)
                .Or(stringLiteral);

            gb.Rule(CreateDatabaseFilespecOptionList).Repeat(SeparatedBy(",", CreateDatabaseFilespecOption));
            gb.Rule(CreateDatabaseFilespecOption)
                .CanBe("SIZE", "=", CreateDatabaseSizeSpec)
                .Or("MAXSIZE", "=", CreateDatabaseMaxSizeSpec)
                .Or("FILEGROWTH", "=", CreateDatabaseGrowthSpec);

            gb.Rule(CreateDatabaseSizeSpec)
                .CanBe(number, Optional(CreateDatabaseSizeUnit))
                .Or(number, StrictIdentifierTerm);

            gb.Rule(CreateDatabaseMaxSizeSpec)
                .CanBe("UNLIMITED")
                .Or(number, Optional(CreateDatabaseSizeUnit))
                .Or(number, StrictIdentifierTerm);

            gb.Rule(CreateDatabaseGrowthSpec)
                .CanBe(number, Optional(CreateDatabaseGrowthUnit))
                .Or(number, StrictIdentifierTerm);

            gb.Rule(CreateDatabaseSizeUnit).OneOf("KB", "MB", "GB", "TB");

            gb.Rule(CreateDatabaseGrowthUnit)
                .CanBe(CreateDatabaseSizeUnit)
                .Or("%");
        }
    }
}
