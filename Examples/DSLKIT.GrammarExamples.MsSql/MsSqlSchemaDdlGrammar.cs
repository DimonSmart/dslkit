using static DSLKIT.Terminals.GrammarPatterns;
namespace DSLKIT.GrammarExamples.MsSql
{
    internal static class MsSqlSchemaDdlGrammar
    {
        public static void BuildTableAndIndexGrammar(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var expression = gb.Rule("Expression");
            var contextualIdentifierTerm = gb.Rule("ContextualIdentifierTerm");
            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var strictQualifiedName = gb.Rule("StrictQualifiedName");
            var qualifiedName = gb.Rule("QualifiedName");
            var searchCondition = gb.Rule("SearchCondition");
            var typeSpec = gb.Rule("TypeSpec");
            var namedOptionValue = gb.Rule("NamedOptionValue");
            var createTableKeyColumnList = gb.Rule("CreateTableKeyColumnList");
            var indexOptionList = gb.Rule("IndexOptionList");
            var indexOnOffValue = gb.Rule("IndexOnOffValue");
            var forSystemTimeStart = context.ForSystemTimeStartTerminal;

            var createTableFileTableClause = gb.Rule("CreateTableFileTableClause");
            var createTableStatement = gb.Rule("CreateTableStatement");
            var createIndexFileStreamClause = gb.Rule("CreateIndexFileStreamClause");
            var createTableOptions = gb.Rule("CreateTableOptions");
            var createTableElementList = gb.Rule("CreateTableElementList");
            var createTableTailClauseList = gb.Rule("CreateTableTailClauseList");
            var createTableTailClause = gb.Rule("CreateTableTailClause");
            var createTablePeriodClause = gb.Rule("CreateTablePeriodClause");
            var createTableOnClause = gb.Rule("CreateTableOnClause");
            var createTableTextImageClause = gb.Rule("CreateTableTextImageClause");
            var createTableElement = gb.Rule("CreateTableElement");
            var createTableColumnDefinition = gb.Rule("CreateTableColumnDefinition");
            var createTableComputedColumn = gb.Rule("CreateTableComputedColumn");
            var createTableColumnSet = gb.Rule("CreateTableColumnSet");
            var createTableConstraint = gb.Rule("CreateTableConstraint");
            var createTableTableIndex = gb.Rule("CreateTableTableIndex");
            var createTableColumnOptionList = gb.Rule("CreateTableColumnOptionList");
            var createTableColumnOption = gb.Rule("CreateTableColumnOption");
            var maskingOptionList = gb.Rule("MaskingOptionList");
            var encryptionOptionList = gb.Rule("EncryptionOptionList");
            var createTableColumnConstraintBody = gb.Rule("CreateTableColumnConstraintBody");
            var createTableTableConstraintBody = gb.Rule("CreateTableTableConstraintBody");
            var createTableColumnKeyClusterType = gb.Rule("CreateTableColumnKeyClusterType");
            var createTableConstraintClusterType = gb.Rule("CreateTableConstraintClusterType");
            var createTableClusterType = gb.Rule("CreateTableClusterType");
            var createTableKeyColumn = gb.Rule("CreateTableKeyColumn");
            var createIndexWithClause = gb.Rule("CreateIndexWithClause");
            var createTableOptionList = gb.Rule("CreateTableOptionList");
            var createTableOption = gb.Rule("CreateTableOption");
            var createTableDurabilityMode = gb.Rule("CreateTableDurabilityMode");
            var alterTableStatement = gb.Rule("AlterTableStatement");
            var alterTableAction = gb.Rule("AlterTableAction");
            var alterTableAddItemList = gb.Rule("AlterTableAddItemList");
            var alterTableAddItem = gb.Rule("AlterTableAddItem");
            var alterTableAlterColumnAction = gb.Rule("AlterTableAlterColumnAction");
            var alterTableColumnOptionList = gb.Rule("AlterTableColumnOptionList");
            var alterTableColumnOption = gb.Rule("AlterTableColumnOption");
            var alterTableDropItemList = gb.Rule("AlterTableDropItemList");
            var alterTableDropItem = gb.Rule("AlterTableDropItem");
            var alterTableCheckMode = gb.Rule("AlterTableCheckMode");
            var alterTableConstraintTarget = gb.Rule("AlterTableConstraintTarget");
            var alterTableTriggerTarget = gb.Rule("AlterTableTriggerTarget");
            var createKeyListIndexHead = gb.Rule("CreateKeyListIndexHead");
            var createKeylessIndexHead = gb.Rule("CreateKeylessIndexHead");
            var createIndexStatement = gb.Rule("CreateIndexStatement");
            var createIndexKeyList = gb.Rule("CreateIndexKeyList");
            var createIndexKeyItem = gb.Rule("CreateIndexKeyItem");
            var createIndexTailClauseList = gb.Rule("CreateIndexTailClauseList");
            var createIndexTailClause = gb.Rule("CreateIndexTailClause");
            var createIndexIncludeClause = gb.Rule("CreateIndexIncludeClause");
            var createIndexIncludeList = gb.Rule("CreateIndexIncludeList");
            var createIndexWhereClause = gb.Rule("CreateIndexWhereClause");
            var createIndexStorageClause = gb.Rule("CreateIndexStorageClause");
            var indexStorageTarget = gb.Rule("IndexStorageTarget");
            var indexFileStreamTarget = gb.Rule("IndexFileStreamTarget");
            var indexOption = gb.Rule("IndexOption");
            var indexOptionName = gb.Rule("IndexOptionName");
            var indexOptionValue = gb.Rule("IndexOptionValue");
            var indexPartitionList = gb.Rule("IndexPartitionList");
            var indexPartitionItem = gb.Rule("IndexPartitionItem");
            var alterIndexStatement = gb.Rule("AlterIndexStatement");
            var alterIndexTarget = gb.Rule("AlterIndexTarget");
            var alterIndexAction = gb.Rule("AlterIndexAction");
            var alterIndexRebuildSpec = gb.Rule("AlterIndexRebuildSpec");
            var alterIndexReorganizeSpec = gb.Rule("AlterIndexReorganizeSpec");
            var alterIndexResumeSpec = gb.Rule("AlterIndexResumeSpec");
            var alterIndexPartitionSelector = gb.Rule("AlterIndexPartitionSelector");
            var createTablePeriodClauseOpt = gb.Rule("CreateTablePeriodClauseOpt");
            var createTableOptionsOpt = gb.Rule("CreateTableOptionsOpt");
            var createTableOnClauseOpt = gb.Rule("CreateTableOnClauseOpt");
            var createTableTextImageClauseOpt = gb.Rule("CreateTableTextImageClauseOpt");
            var createTableFileStreamClauseOpt = gb.Rule("CreateTableFileStreamClauseOpt");
            var createIndexIncludeClauseOpt = gb.Rule("CreateIndexIncludeClauseOpt");
            var createIndexWhereClauseOpt = gb.Rule("CreateIndexWhereClauseOpt");
            var createIndexWithClauseOpt = gb.Rule("CreateIndexWithClauseOpt");
            var createIndexStorageClauseOpt = gb.Rule("CreateIndexStorageClauseOpt");
            var createIndexFileStreamClauseOpt = gb.Rule("CreateIndexFileStreamClauseOpt");
            var schemaDdlIdentifierTerm = gb.Rule("SchemaDdlIdentifierTerm");
            var schemaDdlIdentifierList = gb.Rule("SchemaDdlIdentifierList");

            schemaDdlIdentifierTerm
                .CanBe(strictIdentifierTerm)
                .OneOf("NAME");
            schemaDdlIdentifierList.Repeat(SeparatedBy(",", schemaDdlIdentifierTerm));

            createTableFileTableClause.CanBe("AS", "FILETABLE");
            createTableStatement.CanBe("CREATE", "TABLE", qualifiedName, "(", createTableElementList, ")");
            createTableStatement.CanBe("CREATE", "TABLE", qualifiedName, createTableFileTableClause, Optional(createIndexFileStreamClause));
            createTableStatement.CanBe(
                "CREATE", "TABLE", qualifiedName, createTableFileTableClause, Optional(createIndexFileStreamClause),
                createTableOptions);
            createTableStatement.CanBe("CREATE", "TABLE", qualifiedName, "(", createTableElementList, ")", createTableTailClauseList);
            if (context.HasFeature(MsSqlDialectFeatures.GraphExtensions))
            {
                createTableStatement.CanBe("CREATE", "TABLE", qualifiedName, "(", createTableElementList, ")", "AS", Choice("EDGE", "NODE"));
                createTableStatement.CanBe(
                    "CREATE", "TABLE", qualifiedName, "(", createTableElementList, ")", createTableTailClauseList, "AS",
                    Choice("EDGE", "NODE"));
            }

            createTableTailClauseList.CanBe(
                createTablePeriodClause,
                createTableOptionsOpt,
                createTableOnClauseOpt,
                createTableTextImageClauseOpt,
                createTableFileStreamClauseOpt);
            createTableTailClauseList.CanBe(
                createTableOptions,
                createTableOnClauseOpt,
                createTableTextImageClauseOpt,
                createTableFileStreamClauseOpt);
            createTableTailClauseList.CanBe(
                createTableOnClause,
                createTableTextImageClauseOpt,
                createTableFileStreamClauseOpt);
            createTableTailClauseList.CanBe(createTableTextImageClause, createTableFileStreamClauseOpt);
            createTableTailClauseList.CanBe(createIndexFileStreamClause);
            createTablePeriodClauseOpt.CanBe(Optional(createTablePeriodClause));
            createTableOptionsOpt.CanBe(Optional(createTableOptions));
            createTableOnClauseOpt.CanBe(Optional(createTableOnClause));
            createTableTextImageClauseOpt.CanBe(Optional(createTableTextImageClause));
            createTableFileStreamClauseOpt.CanBe(Optional(createIndexFileStreamClause));

            createTableElementList.Repeat(SeparatedBy(",", createTableElement));
            createTableElement.CanBe(createTableColumnDefinition);
            createTableElement.CanBe(createTableComputedColumn);
            createTableElement.CanBe(createTableColumnSet);
            createTableElement.CanBe(createTableConstraint);
            createTableElement.CanBe(createTableTableIndex);

            createTableColumnDefinition.CanBe(schemaDdlIdentifierTerm, typeSpec, Optional(createTableColumnOptionList));
            createTableColumnOptionList.Repeat(OneOrMore(createTableColumnOption));
            createTableColumnOption.CanBe(Optional("NOT"), "NULL");
            createTableColumnOption.CanBe("PRIMARY", "KEY");
            createTableColumnOption.OneOf("UNIQUE", "SPARSE", "PERSISTED", "ROWGUIDCOL", "COLUMN_SET");
            createTableColumnOption.CanBe("FOR", "ALL_SPARSE_COLUMNS");
            createTableColumnOption.CanBe("FILESTREAM");
            createTableColumnOption.CanBe("DEFAULT", expression);
            createTableColumnOption.CanBe("IDENTITY", Optional("(", expression, ",", expression, ")"));
            createTableColumnOption.CanBe("COLLATE", strictIdentifierTerm);
            createTableColumnOption.CanBe(
                "GENERATED", "ALWAYS", "AS",
                Choice("ROW", "TRANSACTION_ID", "SEQUENCE_NUMBER"),
                Choice("START", "END"),
                Optional("HIDDEN"));
            createTableColumnOption.CanBe("MASKED", "WITH", "(", maskingOptionList, ")");
            createTableColumnOption.CanBe("ENCRYPTED", "WITH", "(", encryptionOptionList, ")");
            createTableColumnOption.CanBe("NOT", "FOR", "REPLICATION");
            createTableColumnOption.CanBe("CHECK", "(", searchCondition, ")");
            createTableColumnOption.CanBe("REFERENCES", qualifiedName, Optional("(", schemaDdlIdentifierList, ")"));
            createTableColumnOption.CanBe("CONSTRAINT", schemaDdlIdentifierTerm, createTableColumnConstraintBody);

            createTableComputedColumn.CanBe(schemaDdlIdentifierTerm, "AS", expression, Optional(createTableColumnOptionList));

            createTableColumnSet.CanBe(schemaDdlIdentifierTerm, typeSpec, "COLUMN_SET", "FOR", "ALL_SPARSE_COLUMNS");

            createTableConstraint.CanBe(Optional("CONSTRAINT", schemaDdlIdentifierTerm), createTableTableConstraintBody);

            createTableColumnConstraintBody.CanBe("PRIMARY", "KEY", Optional(createTableColumnKeyClusterType));
            createTableColumnConstraintBody.CanBe("UNIQUE", Optional(createTableColumnKeyClusterType));
            createTableColumnConstraintBody.CanBe("CHECK", "(", searchCondition, ")");
            createTableColumnConstraintBody.CanBe(
                "FOREIGN", "KEY", "REFERENCES", qualifiedName, Optional("(", schemaDdlIdentifierList, ")"));
            createTableColumnConstraintBody.CanBe("REFERENCES", qualifiedName, Optional("(", schemaDdlIdentifierList, ")"));
            createTableColumnConstraintBody.CanBe("DEFAULT", expression);

            createTableTableConstraintBody.CanBe("PRIMARY", "KEY", Optional("NONCLUSTERED", "HASH"), "(", createTableKeyColumnList, ")");
            createTableTableConstraintBody.CanBe("PRIMARY", "KEY", "NONCLUSTERED", "HASH", "(", createTableKeyColumnList, ")", "WITH", "(", indexOptionList, ")");
            createTableTableConstraintBody.CanBe(
                "PRIMARY", "KEY", createTableConstraintClusterType, "(", createTableKeyColumnList, ")",
                Optional("ON", indexStorageTarget));
            createTableTableConstraintBody.CanBe(
                "PRIMARY", "KEY", Optional(createTableConstraintClusterType), "(", createTableKeyColumnList, ")",
                "WITH", "(", indexOptionList, ")");
            createTableTableConstraintBody.CanBe("PRIMARY", "KEY", createTableConstraintClusterType, "(", createTableKeyColumnList, ")", "WITH", "(", indexOptionList, ")", "ON", indexStorageTarget);
            createTableTableConstraintBody.CanBe("UNIQUE", Optional(createTableConstraintClusterType), "(", createTableKeyColumnList, ")");
            createTableTableConstraintBody.CanBe(
                "UNIQUE", Optional(createTableConstraintClusterType), "(", createTableKeyColumnList, ")", "WITH",
                "(", indexOptionList, ")");
            createTableTableConstraintBody.CanBe("UNIQUE", createTableConstraintClusterType, "(", createTableKeyColumnList, ")", "WITH", "(", indexOptionList, ")", "ON", indexStorageTarget);
            createTableTableConstraintBody.CanBe("CHECK", "(", searchCondition, ")");
            createTableTableConstraintBody.CanBe(
                "FOREIGN", "KEY", "(", schemaDdlIdentifierList, ")", "REFERENCES", qualifiedName,
                Optional("(", schemaDdlIdentifierList, ")"));
            createTableTableConstraintBody.CanBe("DEFAULT", expression, "FOR", schemaDdlIdentifierTerm);
            createTableTableConstraintBody.CanBe("DEFAULT", "(", expression, ")", "FOR", schemaDdlIdentifierTerm);

            createTableColumnKeyClusterType
                .CanBe("CLUSTERED")
                .Or("NONCLUSTERED");

            createTableConstraintClusterType
                .CanBe("NONCLUSTERED", "HASH")
                .Or("CLUSTERED")
                .Or("NONCLUSTERED");

            createTableClusterType
                .CanBe("NONCLUSTERED", "HASH")
                .Or("CLUSTERED", "COLUMNSTORE")
                .Or("NONCLUSTERED", "COLUMNSTORE")
                .Or("CLUSTERED")
                .Or("NONCLUSTERED");

            createTableKeyColumnList.Repeat(SeparatedBy(",", createTableKeyColumn));
            createTableKeyColumn.CanBe(schemaDdlIdentifierTerm, Optional("ASC"));
            createTableKeyColumn.CanBe(schemaDdlIdentifierTerm, "DESC");

            createTableTableIndex.CanBe(
                "INDEX", schemaDdlIdentifierTerm, Optional("NONCLUSTERED", "HASH"), "(", createTableKeyColumnList,
                ")");
            createTableTableIndex.CanBe("INDEX", schemaDdlIdentifierTerm, createTableClusterType, "(", createTableKeyColumnList, ")");
            createTableTableIndex.CanBe(
                "INDEX", schemaDdlIdentifierTerm, Optional("NONCLUSTERED", "HASH"), "(", createTableKeyColumnList,
                ")", createIndexWithClause);
            createTableTableIndex.CanBe("INDEX", schemaDdlIdentifierTerm, createTableClusterType, "(", createTableKeyColumnList, ")", createIndexWithClause);
            createTableTableIndex.CanBe("INDEX", schemaDdlIdentifierTerm, "CLUSTERED", "COLUMNSTORE", Optional(createIndexWithClause));

            createTablePeriodClause.CanBe("PERIOD", forSystemTimeStart, "SYSTEM_TIME", "(", schemaDdlIdentifierTerm, ",", schemaDdlIdentifierTerm, ")");
            createTableOptions.CanBe("WITH", "(", createTableOptionList, ")");
            createTableOptionList.Repeat(SeparatedBy(",", createTableOption));
            createTableOption.CanBe("MEMORY_OPTIMIZED", "=", indexOnOffValue);
            createTableOption.CanBe("DURABILITY", "=", createTableDurabilityMode);
            createTableOption.CanBe(Choice("FILETABLE_DIRECTORY", "FILETABLE_COLLATE_FILENAME"), "=", namedOptionValue);
            createTableOption.CanBe("CLUSTERED", "COLUMNSTORE", "INDEX");
            createTableDurabilityMode.OneOf("SCHEMA_AND_DATA", "SCHEMA_ONLY");
            createTableOnClause.CanBe("ON", indexStorageTarget);
            createTableTextImageClause.CanBe("TEXTIMAGE_ON", indexStorageTarget);

            alterTableStatement.CanBe("ALTER", "TABLE", qualifiedName, alterTableAction);
            alterTableAction.CanBe("ADD", alterTableAddItemList);
            alterTableAction.CanBe("ALTER", "COLUMN", alterTableAlterColumnAction);
            alterTableAction.CanBe("DROP", alterTableDropItemList);
            alterTableAction.CanBe("WITH", alterTableCheckMode, "ADD", createTableConstraint);
            alterTableAction.CanBe(alterTableCheckMode, "CONSTRAINT", alterTableConstraintTarget);
            alterTableAction.CanBe(Choice("ENABLE", "DISABLE"), "TRIGGER", alterTableTriggerTarget);
            alterTableAction.CanBe("ADD", createTablePeriodClause);
            alterTableAction.CanBe("DROP", "PERIOD", forSystemTimeStart, "SYSTEM_TIME");
            alterTableAction.CanBe("SET", "(", indexOptionList, ")");
            alterTableAddItemList.Repeat(SeparatedBy(",", alterTableAddItem));
            alterTableAddItem.CanBe(createTableColumnDefinition);
            alterTableAddItem.CanBe(createTableConstraint);
            alterTableAddItem.CanBe(createTableTableIndex);
            alterTableAddItem.CanBe(createTableComputedColumn);
            alterTableAlterColumnAction.CanBe(schemaDdlIdentifierTerm, typeSpec, Optional(alterTableColumnOptionList));
            alterTableAlterColumnAction.CanBe(schemaDdlIdentifierTerm, Choice("ADD", "DROP"), alterTableColumnOptionList);
            alterTableColumnOptionList.Repeat(OneOrMore(alterTableColumnOption));
            alterTableColumnOption.CanBe(createTableColumnOption);
            alterTableDropItemList.Repeat(SeparatedBy(",", alterTableDropItem));
            alterTableDropItem.CanBe(Choice("COLUMN", "CONSTRAINT"), schemaDdlIdentifierTerm);
            alterTableDropItem.CanBe("CONSTRAINT", "ALL");
            alterTableCheckMode.OneOf("CHECK", "NOCHECK");
            alterTableConstraintTarget
                .CanBe(schemaDdlIdentifierTerm)
                .OneOf("ALL");
            alterTableTriggerTarget
                .CanBe(schemaDdlIdentifierTerm)
                .OneOf("ALL");

            createKeyListIndexHead.CanBe("CREATE", Optional("UNIQUE"), "INDEX", schemaDdlIdentifierTerm);
            createKeyListIndexHead.CanBe("CREATE", Choice("CLUSTERED", "NONCLUSTERED"), "INDEX", schemaDdlIdentifierTerm);
            createKeyListIndexHead.CanBe("CREATE", "UNIQUE", Choice("CLUSTERED", "NONCLUSTERED"), "INDEX", schemaDdlIdentifierTerm);
            createKeyListIndexHead.CanBe("CREATE", "NONCLUSTERED", "COLUMNSTORE", "INDEX", schemaDdlIdentifierTerm);
            createKeylessIndexHead.CanBe("CREATE", "CLUSTERED", "COLUMNSTORE", "INDEX", schemaDdlIdentifierTerm);
            createIndexStatement.CanBe(
                createKeyListIndexHead, "ON", qualifiedName, "(", createIndexKeyList, ")",
                Optional(createIndexTailClauseList));
            createIndexStatement.CanBe(createKeylessIndexHead, "ON", qualifiedName, Optional(createIndexTailClauseList));

            createIndexKeyList.Repeat(SeparatedBy(",", createIndexKeyItem));
            createIndexKeyItem.CanBe(schemaDdlIdentifierTerm, Optional("ASC"));
            createIndexKeyItem.CanBe(schemaDdlIdentifierTerm, "DESC");

            createIndexTailClauseList.CanBe(
                createIndexIncludeClause,
                createIndexWhereClauseOpt,
                createIndexWithClauseOpt,
                createIndexStorageClauseOpt,
                createIndexFileStreamClauseOpt);
            createIndexTailClauseList.CanBe(
                createIndexWhereClause,
                createIndexWithClauseOpt,
                createIndexStorageClauseOpt,
                createIndexFileStreamClauseOpt);
            createIndexTailClauseList.CanBe(
                createIndexWithClause,
                createIndexStorageClauseOpt,
                createIndexFileStreamClauseOpt);
            createIndexTailClauseList.CanBe(createIndexStorageClause, createIndexFileStreamClauseOpt);
            createIndexTailClauseList.CanBe(createIndexFileStreamClause);
            createIndexIncludeClauseOpt.CanBe(Optional(createIndexIncludeClause));
            createIndexWhereClauseOpt.CanBe(Optional(createIndexWhereClause));
            createIndexWithClauseOpt.CanBe(Optional(createIndexWithClause));
            createIndexStorageClauseOpt.CanBe(Optional(createIndexStorageClause));
            createIndexFileStreamClauseOpt.CanBe(Optional(createIndexFileStreamClause));

            createIndexIncludeClause.CanBe("INCLUDE", "(", createIndexIncludeList, ")");
            createIndexIncludeList.Repeat(SeparatedBy(",", schemaDdlIdentifierTerm));
            createIndexWhereClause.CanBe("WHERE", searchCondition);
            createIndexWithClause.CanBe("WITH", "(", indexOptionList, ")");
            createIndexStorageClause.CanBe("ON", indexStorageTarget);
            createIndexFileStreamClause.CanBe("FILESTREAM_ON", indexFileStreamTarget);

            indexStorageTarget.CanBe(qualifiedName, Optional("(", schemaDdlIdentifierTerm, ")"));
            indexFileStreamTarget.CanBe(qualifiedName);
            indexFileStreamTarget.CanBe("NULL");
            indexFileStreamTarget.CanBe(qualifiedName, "(", schemaDdlIdentifierTerm, ")");

            indexOptionList.Repeat(SeparatedBy(",", indexOption));
            indexOptionList.CanBe(indexOptionList, ",");
            indexOption.CanBe(indexOptionName, "=", indexOptionValue);
            indexOption.CanBe(indexOptionName, "(", indexOptionList, ")");
            indexOption.CanBe(indexOptionName, "=", indexOptionValue, "ON", "PARTITIONS", "(", indexPartitionList, ")");

            indexOptionName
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

            indexOptionValue.CanBe(expression);
            indexOptionValue.CanBe(indexOnOffValue);
            indexOptionValue.OneOf("NONE", "SELF", "BLOCKERS", "ROW", "COLUMNSTORE_ARCHIVE");
            indexOptionValue.CanBe(expression, "MINUTES");
            indexOptionValue.CanBe(indexOnOffValue, "(", indexOptionList, ")");
            indexOptionValue.CanBe("(", indexOptionList, ")");
            indexOnOffValue.OneOf("ON", "OFF");

            namedOptionValue.CanBe(expression);
            namedOptionValue.OneOf("ON", "OFF");

            maskingOptionList.CanBe("FUNCTION", "=", expression);

            encryptionOptionList.CanBe("COLUMN_ENCRYPTION_KEY", "=", namedOptionValue);
            encryptionOptionList.CanBe(
                encryptionOptionList, ",", Choice("ENCRYPTION_TYPE", "ALGORITHM", "COLUMN_ENCRYPTION_KEY"), "=",
                namedOptionValue);
            encryptionOptionList.CanBe(Choice("ENCRYPTION_TYPE", "ALGORITHM"), "=", namedOptionValue);

            indexPartitionList.Repeat(SeparatedBy(",", indexPartitionItem));
            indexPartitionItem.CanBe(expression);
            indexPartitionItem.CanBe(expression, "TO", expression);

            alterIndexStatement.CanBe("ALTER", "INDEX", alterIndexTarget, "ON", qualifiedName, alterIndexAction);
            alterIndexTarget
                .CanBe(schemaDdlIdentifierTerm)
                .OneOf("ALL");
            alterIndexAction
                .CanBe("REBUILD")
                .Or("REBUILD", alterIndexRebuildSpec)
                .Or("DISABLE")
                .Or("REORGANIZE")
                .Or("REORGANIZE", alterIndexReorganizeSpec)
                .Or("SET", "(", indexOptionList, ")")
                .Or("RESUME")
                .Or("RESUME", alterIndexResumeSpec)
                .Or("PAUSE")
                .Or("ABORT");

            alterIndexRebuildSpec.CanBe("WITH", "(", indexOptionList, ")");
            alterIndexRebuildSpec.CanBe("PARTITION", "=", alterIndexPartitionSelector, Optional("WITH", "(", indexOptionList, ")"));
            alterIndexReorganizeSpec.CanBe("PARTITION", "=", alterIndexPartitionSelector);
            alterIndexReorganizeSpec.CanBe(Optional("PARTITION", "=", alterIndexPartitionSelector), "WITH", "(", indexOptionList, ")");
            alterIndexResumeSpec.CanBe("WITH", "(", indexOptionList, ")");
            alterIndexPartitionSelector.CanBe(expression);
        }

        public static void BuildDatabaseGrammar(
            MsSqlGrammarContext context)
        {
            var gb = context.Gb;

            var strictIdentifierTerm = gb.Rule("StrictIdentifierTerm");
            var number = context.NumberTerminal;
            var stringLiteral = context.StringLiteralTerminal;

            var createDatabaseStatement = gb.Rule("CreateDatabaseStatement");
            var createDatabaseClauseList = gb.Rule("CreateDatabaseClauseList");
            var createDatabaseClause = gb.Rule("CreateDatabaseClause");
            var createDatabaseContainmentClause = gb.Rule("CreateDatabaseContainmentClause");
            var createDatabaseOnClause = gb.Rule("CreateDatabaseOnClause");
            var createDatabaseOnFilespecSequence = gb.Rule("CreateDatabaseOnFilespecSequence");
            var createDatabaseFilespec = gb.Rule("CreateDatabaseFilespec");
            var createDatabaseFilegroup = gb.Rule("CreateDatabaseFilegroup");
            var createDatabaseFilespecList = gb.Rule("CreateDatabaseFilespecList");
            var createDatabaseCollateClause = gb.Rule("CreateDatabaseCollateClause");
            var createDatabaseWithClause = gb.Rule("CreateDatabaseWithClause");
            var createDatabaseOptionList = gb.Rule("CreateDatabaseOptionList");
            var createDatabaseOption = gb.Rule("CreateDatabaseOption");
            var createDatabaseOptionValue = gb.Rule("CreateDatabaseOptionValue");
            var createDatabaseOnOffValue = gb.Rule("CreateDatabaseOnOffValue");
            var createDatabaseFilestreamOptionList = gb.Rule("CreateDatabaseFilestreamOptionList");
            var createDatabaseFilestreamOption = gb.Rule("CreateDatabaseFilestreamOption");
            var createDatabaseNonTransactedAccessValue = gb.Rule("CreateDatabaseNonTransactedAccessValue");
            var createDatabaseFileName = gb.Rule("CreateDatabaseFileName");
            var createDatabaseFilespecOptionList = gb.Rule("CreateDatabaseFilespecOptionList");
            var createDatabaseFilespecOption = gb.Rule("CreateDatabaseFilespecOption");
            var createDatabaseSizeSpec = gb.Rule("CreateDatabaseSizeSpec");
            var createDatabaseMaxSizeSpec = gb.Rule("CreateDatabaseMaxSizeSpec");
            var createDatabaseGrowthSpec = gb.Rule("CreateDatabaseGrowthSpec");
            var createDatabaseSizeUnit = gb.Rule("CreateDatabaseSizeUnit");
            var createDatabaseGrowthUnit = gb.Rule("CreateDatabaseGrowthUnit");
            var createDatabaseOnClauseOpt = gb.Rule("CreateDatabaseOnClauseOpt");
            var createDatabaseCollateClauseOpt = gb.Rule("CreateDatabaseCollateClauseOpt");
            var createDatabaseWithClauseOpt = gb.Rule("CreateDatabaseWithClauseOpt");

            createDatabaseStatement.CanBe("CREATE", "DATABASE", strictIdentifierTerm, Optional(createDatabaseClauseList));
            createDatabaseClauseList.CanBe(
                createDatabaseContainmentClause,
                createDatabaseOnClauseOpt,
                createDatabaseCollateClauseOpt,
                createDatabaseWithClauseOpt);
            createDatabaseClauseList.CanBe(
                createDatabaseOnClause,
                createDatabaseCollateClauseOpt,
                createDatabaseWithClauseOpt);
            createDatabaseClauseList.CanBe(createDatabaseCollateClause, createDatabaseWithClauseOpt);
            createDatabaseClauseList.CanBe(createDatabaseWithClause);
            createDatabaseOnClauseOpt.CanBe(Optional(createDatabaseOnClause));
            createDatabaseCollateClauseOpt.CanBe(Optional(createDatabaseCollateClause));
            createDatabaseWithClauseOpt.CanBe(Optional(createDatabaseWithClause));

            createDatabaseContainmentClause.CanBe("CONTAINMENT", "=", Choice("NONE", "PARTIAL"));

            createDatabaseOnClause.CanBe("ON", Optional("PRIMARY"), createDatabaseOnFilespecSequence);
            createDatabaseOnFilespecSequence.CanBe(createDatabaseFilespec);
            createDatabaseOnFilespecSequence.CanBe(
                createDatabaseFilespec, ",", Choice(createDatabaseOnFilespecSequence, createDatabaseFilegroup));
            createDatabaseOnFilespecSequence.CanBe(createDatabaseFilespec, ",", "LOG", "ON", createDatabaseFilespecList);

            createDatabaseFilespecList.Repeat(SeparatedBy(",", createDatabaseFilespec));

            createDatabaseFilegroup.CanBe("FILEGROUP", strictIdentifierTerm, Optional("DEFAULT"), createDatabaseOnFilespecSequence);
            createDatabaseFilegroup.CanBe(
                "FILEGROUP", strictIdentifierTerm, "CONTAINS", "FILESTREAM", Optional("DEFAULT"),
                createDatabaseOnFilespecSequence);
            createDatabaseFilegroup.CanBe("FILEGROUP", strictIdentifierTerm, "CONTAINS", "MEMORY_OPTIMIZED_DATA", createDatabaseOnFilespecSequence);

            createDatabaseCollateClause.CanBe("COLLATE", strictIdentifierTerm);

            createDatabaseWithClause.CanBe("WITH", createDatabaseOptionList);
            createDatabaseOptionList.Repeat(SeparatedBy(",", createDatabaseOption));

            createDatabaseOption.CanBe("FILESTREAM", "(", createDatabaseFilestreamOptionList, ")");
            createDatabaseOption.CanBe(Choice("DEFAULT_FULLTEXT_LANGUAGE", "DEFAULT_LANGUAGE"), "=", createDatabaseOptionValue);
            createDatabaseOption.CanBe(Choice("NESTED_TRIGGERS", "TRANSFORM_NOISE_WORDS"), "=", createDatabaseOnOffValue);
            createDatabaseOption.CanBe("TWO_DIGIT_YEAR_CUTOFF", "=", number);
            createDatabaseOption.CanBe("DB_CHAINING", Optional("="), createDatabaseOnOffValue);
            createDatabaseOption.CanBe("TRUSTWORTHY", Optional("="), createDatabaseOnOffValue);
            createDatabaseOption.CanBe("LEDGER", "=", createDatabaseOnOffValue);
            createDatabaseOption.CanBe(
                "PERSISTENT_LOG_BUFFER",
                "=",
                "ON",
                "(",
                "DIRECTORY_NAME",
                "=",
                stringLiteral,
                ")");

            createDatabaseOptionValue.CanBe(number);
            createDatabaseOptionValue.CanBe(strictIdentifierTerm);
            createDatabaseOptionValue.CanBe(stringLiteral);

            createDatabaseOnOffValue.OneOf("ON", "OFF");

            createDatabaseFilestreamOptionList.Repeat(SeparatedBy(",", createDatabaseFilestreamOption));
            createDatabaseFilestreamOption.CanBe("NON_TRANSACTED_ACCESS", "=", createDatabaseNonTransactedAccessValue);
            createDatabaseFilestreamOption.CanBe("DIRECTORY_NAME", "=", stringLiteral);
            createDatabaseNonTransactedAccessValue.OneOf("OFF", "READ_ONLY", "FULL");

            createDatabaseFilespec.CanBe(
                "(",
                "NAME",
                "=",
                createDatabaseFileName,
                ",",
                "FILENAME",
                "=",
                stringLiteral,
                ")");
            createDatabaseFilespec.CanBe(
                "(",
                "NAME",
                "=",
                createDatabaseFileName,
                ",",
                "FILENAME",
                "=",
                stringLiteral,
                ",",
                createDatabaseFilespecOptionList,
                ")");

            createDatabaseFileName.CanBe(strictIdentifierTerm);
            createDatabaseFileName.CanBe(stringLiteral);

            createDatabaseFilespecOptionList.Repeat(SeparatedBy(",", createDatabaseFilespecOption));
            createDatabaseFilespecOption.CanBe("SIZE", "=", createDatabaseSizeSpec);
            createDatabaseFilespecOption.CanBe("MAXSIZE", "=", createDatabaseMaxSizeSpec);
            createDatabaseFilespecOption.CanBe("FILEGROWTH", "=", createDatabaseGrowthSpec);

            createDatabaseSizeSpec.CanBe(number, Optional(createDatabaseSizeUnit));
            createDatabaseSizeSpec.CanBe(number, strictIdentifierTerm);

            createDatabaseMaxSizeSpec.CanBe("UNLIMITED");
            createDatabaseMaxSizeSpec.CanBe(number, Optional(createDatabaseSizeUnit));
            createDatabaseMaxSizeSpec.CanBe(number, strictIdentifierTerm);

            createDatabaseGrowthSpec.CanBe(number, Optional(createDatabaseGrowthUnit));
            createDatabaseGrowthSpec.CanBe(number, strictIdentifierTerm);

            createDatabaseSizeUnit.OneOf("KB", "MB", "GB", "TB");

            createDatabaseGrowthUnit.CanBe(createDatabaseSizeUnit);
            createDatabaseGrowthUnit.CanBe("%");
        }
    }
}
