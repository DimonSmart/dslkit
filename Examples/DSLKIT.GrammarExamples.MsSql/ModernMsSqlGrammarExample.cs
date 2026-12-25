using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using DSLKIT.Formatting;
using DSLKIT.Lexer;
using DSLKIT.NonTerminals;
using DSLKIT.Parser;
using DSLKIT.SpecialTerms;
using DSLKIT.Terminals;
using DSLKIT.Tokens;

namespace DSLKIT.GrammarExamples.MsSql
{
    [Flags]
    public enum MsSqlDialectFeatures
    {
        SqlServerCore = 1,
        ExternalObjects = 2,
        SynapseExtensions = 4,
        GraphExtensions = 8,
        SqlCmdPreprocessing = 16,
        SnowflakeCompat = 32,
        All = SqlServerCore | ExternalObjects | SynapseExtensions | GraphExtensions | SqlCmdPreprocessing
    }

    /// <summary>
    /// SQL Server 2022 / Azure SQL query-language grammar subset.
    /// Focus: SELECT, CTE, joins, set operators, window functions and CASE.
    /// </summary>
    public static class ModernMsSqlGrammarExample
    {
        private static readonly ConcurrentDictionary<MsSqlDialectFeatures, Lazy<GrammarResources>> GrammarCache = new();

        public static IGrammar BuildGrammar()
        {
            return BuildGrammar(MsSqlDialectFeatures.All);
        }

        public static IGrammar BuildGrammar(SqlDialect dialect)
        {
            return BuildGrammar(SqlDialectGrammarModules.GetDefaultFeatures(dialect));
        }

        public static IGrammar BuildGrammar(MsSqlDialectFeatures dialectFeatures)
        {
            return GetGrammarResources(dialectFeatures).Grammar;
        }

        public static ParseResult ParseBatch(string source)
        {
            return ParseBatch(source, MsSqlDialectFeatures.All);
        }

        public static ParseResult ParseBatch(string source, SqlDialect dialect)
        {
            return ParseBatch(source, SqlDialectGrammarModules.GetDefaultFeatures(dialect));
        }

        public static ParseResult ParseBatch(string source, MsSqlDialectFeatures dialectFeatures)
        {
            ArgumentNullException.ThrowIfNull(source);

            var grammarResources = GetGrammarResources(dialectFeatures);
            var lexer = new Lexer.Lexer(grammarResources.LexerSettings);
            var parser = new SyntaxParser(grammarResources.Grammar);

            var rawTokens = lexer.GetTokens(new StringSourceStream(source)).ToList();
            var lexerError = rawTokens.OfType<ErrorToken>().FirstOrDefault();
            if (lexerError != null)
            {
                return new ParseResult
                {
                    Error = new ParseErrorDescription
                    {
                        Message = $"Lexer error: {lexerError.ErrorMessage}",
                        ErrorPosition = lexerError.Position,
                        ActualTokenText = lexerError.OriginalString
                    }
                };
            }

            var tokens = BuildSignificantTokensWithTrivia(rawTokens);

            return parser.Parse(tokens);
        }

        public static SqlScriptDocumentParseResult ParseDocument(string source)
        {
            return ParseDocument(source, MsSqlDialectFeatures.All);
        }

        public static SqlScriptDocumentParseResult ParseDocument(string source, SqlDialect dialect)
        {
            return ParseDocument(source, SqlDialectGrammarModules.GetDefaultFeatures(dialect));
        }

        public static SqlScriptDocumentParseResult ParseDocument(string source, MsSqlDialectFeatures dialectFeatures)
        {
            ArgumentNullException.ThrowIfNull(source);

            var segments = SqlServerScriptPreprocessor.Split(
                source,
                HasFeature(dialectFeatures, MsSqlDialectFeatures.SqlCmdPreprocessing));
            if (segments.Count == 0)
            {
                var emptyBatchParseResult = ParseBatch(source, dialectFeatures);
                if (!emptyBatchParseResult.IsSuccess)
                {
                    return new SqlScriptDocumentParseResult
                    {
                        Error = emptyBatchParseResult.Error
                    };
                }

                return new SqlScriptDocumentParseResult
                {
                    Document = new SqlScriptDocument
                    {
                        Segments =
                        [
                            new SqlBatchDocumentNode
                            {
                                StartPosition = 0,
                                Text = source,
                                ParseResult = emptyBatchParseResult
                            }
                        ]
                    }
                };
            }

            var documentNodes = new List<SqlScriptDocumentNode>(segments.Count);
            foreach (var segment in segments)
            {
                if (segment.Kind == SqlScriptSegmentKind.Batch)
                {
                    var batchParseResult = ParseBatch(segment.Text, dialectFeatures);
                    if (!batchParseResult.IsSuccess)
                    {
                        return new SqlScriptDocumentParseResult
                        {
                            Error = OffsetParseError(batchParseResult, segment.StartPosition).Error
                        };
                    }

                    documentNodes.Add(new SqlBatchDocumentNode
                    {
                        StartPosition = segment.StartPosition,
                        Text = segment.Text,
                        ParseResult = batchParseResult
                    });
                    continue;
                }

                if (segment.Kind == SqlScriptSegmentKind.BatchSeparator)
                {
                    documentNodes.Add(new SqlBatchSeparatorDocumentNode
                    {
                        StartPosition = segment.StartPosition,
                        Text = segment.Text,
                        RepeatCount = segment.BatchRepeatCount
                    });
                    continue;
                }

                documentNodes.Add(new SqlcmdCommandDocumentNode
                {
                    StartPosition = segment.StartPosition,
                    Text = segment.Text
                });
            }

            return new SqlScriptDocumentParseResult
            {
                Document = new SqlScriptDocument
                {
                    Segments = documentNodes
                }
            };
        }

        public static void ParseBatchOrThrow(string source)
        {
            var parseResult = ParseBatch(source);
            if (!parseResult.IsSuccess)
            {
                throw new InvalidOperationException(
                    $"Parse failed. Position: {parseResult.Error?.ErrorPosition}. Message: {parseResult.Error?.Message}");
            }
        }

        public static LexerSettings CreateLexerSettings(IGrammar grammar)
        {
            var settings = new LexerSettings();
            foreach (var terminal in grammar.Terminals)
            {
                settings.Add(terminal);
            }

            return settings;
        }

        private static ParseResult OffsetParseError(ParseResult parseResult, int startPosition)
        {
            if (parseResult.Error == null)
            {
                return parseResult;
            }

            return new ParseResult
            {
                Error = parseResult.Error with
                {
                    ErrorPosition = parseResult.Error.ErrorPosition + startPosition
                }
            };
        }

        private static IReadOnlyList<IToken> BuildSignificantTokensWithTrivia(IReadOnlyList<IToken> rawTokens)
        {
            var significantTokens = new List<IToken>(rawTokens.Count);
            var pendingTrivia = new List<IToken>();

            foreach (var token in rawTokens)
            {
                if (IsTriviaToken(token))
                {
                    pendingTrivia.Add(token);
                    continue;
                }

                if (token.Terminal is IEofTerminal)
                {
                    if (pendingTrivia.Count > 0 && significantTokens.Count > 0)
                    {
                        significantTokens[^1] = WithTrailingTrivia(significantTokens[^1], pendingTrivia);
                        pendingTrivia.Clear();
                    }

                    continue;
                }

                if (pendingTrivia.Count == 0)
                {
                    significantTokens.Add(token);
                    continue;
                }

                var tokenWithLeadingTrivia = WithLeadingTrivia(token, pendingTrivia);
                significantTokens.Add(tokenWithLeadingTrivia);
                pendingTrivia.Clear();
            }

            if (pendingTrivia.Count == 0 || significantTokens.Count == 0)
            {
                return significantTokens;
            }

            var lastToken = significantTokens[^1];
            significantTokens[^1] = WithTrailingTrivia(lastToken, pendingTrivia);
            return significantTokens;
        }

        private static IGrammar BuildGrammarCore(MsSqlDialectFeatures dialectFeatures)
        {
            var identifier = new IdentifierTerminal(allowDot: false);

            var bracketIdentifier = new RegExpTerminal(
                "BracketIdentifier",
                @"\G\[(?:[^\]\r\n]|]])+\]",
                previewChar: '[',
                flags: TermFlags.Identifier);

            var quotedIdentifier = new RegExpTerminal(
                "QuotedIdentifier",
                "\\G\"(?:[^\"]|\"\")+\"",
                previewChar: '"',
                flags: TermFlags.Identifier);

            var variable = new RegExpTerminal(
                "Variable",
                @"\G(?i)@@?[a-z_][a-z0-9_@$#]*",
                previewChar: '@',
                flags: TermFlags.Identifier);

            var tempIdentifier = new RegExpTerminal(
                "TempIdentifier",
                @"\G##?[a-z_][a-z0-9_$#]*",
                previewChar: '#',
                flags: TermFlags.Identifier);

            // SQLCMD/SSDT substitution variables: $(DatabaseName), $(SQLCMDSERVER), etc.
            // Treated as preprocessor placeholders — recognised as identifiers so the
            // formatter can round-trip scripts that contain them unchanged.
            var sqlcmdVariable = new RegExpTerminal(
                "SqlcmdVariable",
                @"\G\$\([a-zA-Z_][a-zA-Z0-9_]*\)",
                previewChar: '$',
                flags: TermFlags.Identifier);

            var forSystemTimeStart = new ContextualKeywordTerminal(
                "FOR",
                "FOR_SYSTEM_TIME_START",
                "SYSTEM_TIME");

            var forPathStart = new ContextualKeywordTerminal(
                "FOR",
                "FOR_PATH_START",
                "PATH");

            var withCheckOptionStart = new ContextualKeywordTerminal(
                "WITH",
                "WITH_CHECK_OPTION_START",
                "CHECK",
                "OPTION");

            // SQL Graph pseudo-column references: $node_id, $from_id, $to_id, etc.
            var graphColumnRef = new RegExpTerminal(
                "GraphColumnRef",
                @"\G\$[a-zA-Z_][a-zA-Z0-9_]*",
                previewChar: '$',
                flags: TermFlags.Identifier);

            var number = new NumberTerminal("Number", NumberStyle.SqlNumber, new NumberOptions { AllowHex = true });
            var stringLiteral = new QuotedStringTerminal("String", StringStyle.SqlSingleQuoted);

            var gb = new GrammarBuilder()
                .WithGrammarName("mssql-2022-query")
                .WithKeywordPolicy(wholeWord: true, ignoreCase: true)
                .AddTerminal(new SpaceTerminal())
                .AddTerminal(new SingleLineCommentTerminal("--"))
                .AddTerminal(new MultiLineCommentTerminal("/*", "*/"))
                .AddTerminal(identifier)
                .AddTerminal(bracketIdentifier)
                .AddTerminal(quotedIdentifier)
                .AddTerminal(variable)
                .AddTerminal(tempIdentifier)
                .AddTerminal(number)
                .AddTerminal(stringLiteral)
                .AddTerminal(sqlcmdVariable)
                .AddTerminal(forSystemTimeStart)
                .AddTerminal(forPathStart)
                .AddTerminal(withCheckOptionStart);
            if (HasFeature(dialectFeatures, MsSqlDialectFeatures.GraphExtensions))
            {
                gb.AddTerminal(graphColumnRef);
            }

            // Resolve known LALR(1) ambiguities explicitly.
            gb.OnShiftReduce("IfStatement", "ELSE", Resolve.Shift); // dangling ELSE binds to nearest IF
            gb.OnShiftReduce("QueryUnionExpression", "UNION", Resolve.Reduce);
            gb.OnShiftReduce("QueryUnionExpression", "EXCEPT", Resolve.Reduce);
            gb.OnShiftReduce("QueryIntersectExpression", "INTERSECT", Resolve.Reduce);
            var grammarContext = new MsSqlGrammarContext(
                gb,
                dialectFeatures,
                identifier,
                bracketIdentifier,
                quotedIdentifier,
                tempIdentifier,
                variable,
                sqlcmdVariable,
                number,
                stringLiteral,
                forSystemTimeStart,
                forPathStart,
                graphColumnRef);
            var dialectModuleContext = new SqlDialectGrammarModuleContext(
                grammarContext,
                new SqlDialectGrammarExtensionPoints(
                    gb.Rule("WithClause"),
                    gb.Rule("CreateViewHead"),
                    gb.Rule("BulkInsertStatement"),
                    gb.Rule("BulkInsertOptionList"),
                    gb.Rule("MatchGraphPath"),
                    gb.Rule("MatchGraphStep"),
                    gb.Rule("MatchGraphStepChain"),
                    gb.Rule("MatchGraphShortestPath"),
                    gb.Rule("MatchGraphShortestPathBody"),
                    gb.Rule("CreateTableAsSelectStatement"),
                    gb.Rule("PredictArgList"),
                    gb.Rule("PredictArg"),
                    gb.Rule("CreateSecurityPolicyStatement"),
                    gb.Rule("AlterSecurityPolicyStatement"),
                    gb.Rule("SecurityPolicyClauseList"),
                    gb.Rule("SecurityPolicyClause"),
                    gb.Rule("SecurityPolicyOptionList"),
                    gb.Rule("SecurityPolicyOption"),
                    gb.Rule("SecurityPolicyOptionName"),
                    gb.Rule("CreateExternalTableStatement"),
                    gb.Rule("ExternalTableOptionList"),
                    gb.Rule("CreateExternalDataSourceStatement"),
                    gb.Rule("ExternalDataSourceOptionList"),
                    gb.Rule("MergeStatement"),
                    gb.Rule("CreateTableElementList")));
            var statementRegistry = new MsSqlStatementRegistry();
            statementRegistry.Add(gb.Rule("QueryStatementNoLeadingWith"), gb.Rule("ImplicitQueryStatementNoLeadingWith"));
            statementRegistry.Add(gb.Rule("UpdateStatement"));
            statementRegistry.Add(gb.Rule("InsertStatement"));
            statementRegistry.Add(gb.Rule("DeleteStatement"));
            statementRegistry.Add(gb.Rule("IfStatement"));
            statementRegistry.Add(gb.Rule("BeginEndStatement"));
            statementRegistry.Add(gb.Rule("WhileStatement"));
            statementRegistry.Add(gb.Rule("SetStatement"));
            statementRegistry.Add(gb.Rule("PrintStatement"));
            statementRegistry.Add(gb.Rule("DeclareStatement"));
            statementRegistry.Add(gb.Rule("ReturnStatement"), allowedInFunctionPrelude: false);
            statementRegistry.Add(gb.Rule("TransactionStatement"));
            statementRegistry.Add(gb.Rule("RaiserrorStatement"));
            statementRegistry.Add(gb.Rule("ThrowStatement"));
            statementRegistry.Add(gb.Rule("LoopControlStatement"));
            statementRegistry.Add(gb.Rule("GotoStatement"));
            statementRegistry.Add(gb.Rule("LabelStatement"), gb.Rule("LabelOnlyStatement"));
            statementRegistry.Add(gb.Rule("ExecuteStatement"));
            statementRegistry.Add(gb.Rule("UseStatement"));
            statementRegistry.Add(gb.Rule("CreateProcStatement"));
            statementRegistry.Add(gb.Rule("CreateFunctionStatement"));
            statementRegistry.Add(gb.Rule("GrantStatement"));
            statementRegistry.Add(gb.Rule("DbccStatement"));
            statementRegistry.Add(gb.Rule("DropProcStatement"));
            statementRegistry.Add(gb.Rule("DropTableStatement"));
            statementRegistry.Add(gb.Rule("DropViewStatement"));
            statementRegistry.Add(gb.Rule("DropIndexStatement"));
            statementRegistry.Add(gb.Rule("DropStatisticsStatement"));
            statementRegistry.Add(gb.Rule("DropDatabaseStatement"));
            statementRegistry.Add(gb.Rule("CreateRoleStatement"));
            statementRegistry.Add(gb.Rule("CreateSchemaStatement"));
            statementRegistry.Add(gb.Rule("CreateViewStatement"));
            statementRegistry.Add(gb.Rule("CreateTableStatement"));
            statementRegistry.Add(gb.Rule("AlterTableStatement"));
            statementRegistry.Add(gb.Rule("CreateIndexStatement"));
            statementRegistry.Add(gb.Rule("AlterIndexStatement"));
            statementRegistry.Add(gb.Rule("CreateDatabaseStatement"));
            statementRegistry.Add(gb.Rule("CreateTriggerStatement"));
            statementRegistry.Add(gb.Rule("DropTriggerStatement"));
            statementRegistry.Add(gb.Rule("TryCatchStatement"));
            statementRegistry.Add(gb.Rule("TruncateStatement"));
            statementRegistry.Add(gb.Rule("AlterDatabaseStatement"));
            statementRegistry.Add(gb.Rule("DeclareCursorStatement"));
            statementRegistry.Add(gb.Rule("CursorOperationStatement"));
            statementRegistry.Add(gb.Rule("WaitforStatement"));
            statementRegistry.Add(gb.Rule("CreateLoginStatement"));
            statementRegistry.Add(gb.Rule("CheckpointStatement"));
            statementRegistry.Add(gb.Rule("CreateUserStatement"));
            statementRegistry.Add(gb.Rule("CreateStatisticsStatement"));
            statementRegistry.Add(gb.Rule("UpdateStatisticsStatement"));
            statementRegistry.Add(gb.Rule("DropTypeStatement"));
            statementRegistry.Add(gb.Rule("DropColumnEncryptionKeyStatement"));
            statementRegistry.Add(gb.Rule("RevertStatement"));
            statementRegistry.Add(gb.Rule("DropEventSessionStatement"));
            statementRegistry.Add(gb.Rule("CreateTypeStatement"));
            SqlDialectGrammarModules.Resolve(dialectFeatures).RegisterStatements(statementRegistry, dialectModuleContext);

            var statementNoLeadingWithAlternatives = statementRegistry.CreateTopLevelAlternatives();
            var implicitStatementNoLeadingWithAlternatives = statementRegistry.CreateImplicitAlternatives();
            var createFunctionPreludeStatementNoLeadingWithAlternatives = statementRegistry.CreateFunctionPreludeAlternatives();
            var createFunctionImplicitPreludeStatementNoLeadingWithAlternatives = statementRegistry.CreateFunctionImplicitPreludeAlternatives();
            var leadingWithStatementAlternatives = SqlDialectGrammarModules
                .Resolve(dialectFeatures)
                .CreateLeadingWithStatementAlternatives(dialectModuleContext);

            MsSqlScriptGrammar.Build(grammarContext, leadingWithStatementAlternatives, statementNoLeadingWithAlternatives, implicitStatementNoLeadingWithAlternatives);
            MsSqlDmlGrammar.Build(grammarContext);
            MsSqlProceduralGrammar.Build(grammarContext);

            MsSqlExecutionGrammar.Build(grammarContext);
            MsSqlProgrammableObjectsGrammar.Build(grammarContext, withCheckOptionStart, createFunctionPreludeStatementNoLeadingWithAlternatives, createFunctionImplicitPreludeStatementNoLeadingWithAlternatives);

            MsSqlSecurityAndAdminGrammar.BuildPreQuery(grammarContext);
            MsSqlSchemaDdlGrammar.BuildTableAndIndexGrammar(grammarContext);

            MsSqlSchemaDdlGrammar.BuildDatabaseGrammar(grammarContext);

            MsSqlQueryGrammar.Build(grammarContext);
            MsSqlTableSourceGrammar.Build(grammarContext);
            MsSqlExpressionGrammar.Build(grammarContext);

            MsSqlSecurityAndAdminGrammar.BuildPostQuery(grammarContext);
            MsSqlUpdateStatisticsGrammar.Build(grammarContext);
            MsSqlExtensionsGrammar.BuildMergeGrammar(gb);
            SqlDialectGrammarModules.Resolve(dialectFeatures).Apply(dialectModuleContext);

            return gb.BuildGrammar("Script");
        }

        private static GrammarResources GetGrammarResources(MsSqlDialectFeatures dialectFeatures)
        {
            var normalizedFeatures = NormalizeGrammarFeatures(dialectFeatures);
            return GrammarCache.GetOrAdd(
                normalizedFeatures,
                static features => new Lazy<GrammarResources>(() => CreateGrammarResources(features))).Value;
        }

        private static GrammarResources CreateGrammarResources(MsSqlDialectFeatures dialectFeatures)
        {
            var grammar = BuildGrammarCore(dialectFeatures);
            var lexerSettings = CreateLexerSettings(grammar);
            return new GrammarResources(grammar, lexerSettings);
        }

        private static bool IsTriviaToken(IToken token)
        {
            var terminalFlags = token.Terminal?.Flags;
            return terminalFlags == TermFlags.Space || terminalFlags == TermFlags.Comment;
        }

        private static bool HasFeature(MsSqlDialectFeatures dialectFeatures, MsSqlDialectFeatures feature)
        {
            return (dialectFeatures & feature) == feature;
        }

        private static MsSqlDialectFeatures NormalizeGrammarFeatures(MsSqlDialectFeatures dialectFeatures)
        {
            return SqlDialectGrammarModules.NormalizeFeatures(dialectFeatures);
        }

        private static IToken WithLeadingTrivia(IToken token, IEnumerable<IToken> leadingTrivia)
        {
            var trivia = token.Trivia;
            return token.WithTrivia(new FormattingTrivia(
                [.. trivia.LeadingTrivia, .. leadingTrivia],
                trivia.TrailingTrivia));
        }

        private static IToken WithTrailingTrivia(IToken token, IEnumerable<IToken> trailingTrivia)
        {
            var trivia = token.Trivia;
            return token.WithTrivia(new FormattingTrivia(
                trivia.LeadingTrivia,
                [.. trivia.TrailingTrivia, .. trailingTrivia]));
        }

        private sealed record GrammarResources(
            IGrammar Grammar,
            LexerSettings LexerSettings);
    }
}

