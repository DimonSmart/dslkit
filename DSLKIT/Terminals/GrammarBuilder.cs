using System;
using System.Collections.Generic;
using System.Linq;
using DSLKIT.Ast;
using DSLKIT.Base;
using DSLKIT.NonTerminals;
using DSLKIT.Parser;
using DSLKIT.Parser.ExtendedGrammar;
using DSLKIT.SpecialTerms;
using static DSLKIT.SpecialTerms.EmptyTerm;

namespace DSLKIT.Terminals
{
    public class GrammarBuilder
    {
        private readonly Dictionary<string, INonTerminal> _nonTerminals =
            new Dictionary<string, INonTerminal>(64, StringComparer.Ordinal);

        private readonly IList<Production> _productions = new List<Production>(128);

        private readonly Dictionary<string, ITerminal> _terminals =
            new Dictionary<string, ITerminal>(256, StringComparer.Ordinal);

        private readonly Dictionary<string, ITerminal> _keywordTerminals =
            new Dictionary<string, ITerminal>(256, StringComparer.Ordinal);

        private readonly Dictionary<string, PrecedenceRule> _precedenceByTerminalName =
            new Dictionary<string, PrecedenceRule>(64, StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, Resolve> _shiftReduceResolutions =
            new Dictionary<string, Resolve>(64, StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<Production, AstNodeBinding> _productionAstBindings =
            new Dictionary<Production, AstNodeBinding>(64);

        private readonly Dictionary<INonTerminal, AstNodeBinding> _nonTerminalAstBindings =
            new Dictionary<INonTerminal, AstNodeBinding>(64);

        private readonly Dictionary<RepetitionRulePattern, INonTerminal> _inlineRepetitions =
            new Dictionary<RepetitionRulePattern, INonTerminal>();

        private readonly HashSet<string> _generatedRepetitionNames =
            new HashSet<string>(StringComparer.Ordinal);

        private readonly HashSet<RepetitionRulePattern> _repetitions = [];

        private int _nextRepetitionId;

        private IEofTerminal _eof = EofTerminal.Instance;

        private string _name = string.Empty;
        private int _precedenceLevel;
        private bool _keywordWholeWord;
        private bool _keywordIgnoreCase;
        private bool _strictConflicts;
        private Type? _enumSymbolType;
        private IdentifierTerminal? _contextualIdentifier;
        private HashSet<string>? _contextualKeywords;

        internal INonTerminal GetOrAddNonTerminal(string nonTerminalName)
        {
            if (_nonTerminals.TryGetValue(nonTerminalName, out var existingNonTerminal))
            {
                return existingNonTerminal;
            }

            var nonTerminal = new NonTerminal(nonTerminalName);
            _nonTerminals[nonTerminalName] = nonTerminal;
            return nonTerminal;
        }

        internal INonTerminal AddNonTerminal(INonTerminal nonTerminal)
        {
            if (nonTerminal is GrammarRuleBuilder rule)
                nonTerminal = rule.Symbol;
            if (_nonTerminals.TryGetValue(nonTerminal.DictionaryKey, out var existingNonTerminal))
            {
                return existingNonTerminal;
            }

            _nonTerminals[nonTerminal.DictionaryKey] = nonTerminal;
            return nonTerminal;
        }

        internal string GetEnumSymbolName(Enum symbol)
        {
            ArgumentNullException.ThrowIfNull(symbol);
            var type = symbol.GetType();
            var name = Enum.GetName(type, symbol)
                ?? throw new ArgumentException($"'{symbol}' is not a named value of {type.Name}.", nameof(symbol));
            if (_enumSymbolType == null)
            {
                if (Enum.GetValues(type).Cast<object>().Distinct().Count() != Enum.GetNames(type).Length)
                    throw new ArgumentException($"Grammar symbol enum '{type.Name}' contains aliases.", nameof(symbol));
                _enumSymbolType = type;
            }
            else if (_enumSymbolType != type)
            {
                throw new ArgumentException($"Grammar already uses the '{_enumSymbolType.Name}' symbol catalog.", nameof(symbol));
            }

            return name;
        }

        public GrammarBuilder AddTerminal(ITerminal terminal)
        {
            AddTerminalBody(terminal);
            return this;
        }

        internal ITerminal AddTerminalBody(ITerminal terminal)
        {
            if (!_terminals.TryGetValue(terminal.DictionaryKey, out var newTerminal))
            {
                _terminals[terminal.DictionaryKey] = terminal;
                newTerminal = terminal;
            }

            if (terminal.Flags != newTerminal.Flags)
            {
                throw new InvalidOperationException(
                    $"Different flags for same terminal:[{terminal}] Expected flag:[{terminal.Flags}], Got:[{newTerminal.Flags}]");
            }

            return newTerminal;
        }

        internal ITerminal GetOrAddKeywordTerminal(string keyword)
        {
            var terminal = CreateKeywordTerminal(keyword);
            if (_keywordTerminals.TryGetValue(terminal.DictionaryKey, out var existingTerminal))
            {
                return existingTerminal;
            }

            existingTerminal = AddTerminalBody(terminal);
            _keywordTerminals[terminal.DictionaryKey] = existingTerminal;
            return existingTerminal;
        }

        public GrammarBuilder WithGrammarName(string name)
        {
            _name = name;
            return this;
        }

        /// <summary>
        /// Allows the named, registered keywords to act as identifiers only when the parser
        /// has no action for the original keyword. Does not add productions or lexical tokens.
        /// </summary>
        public GrammarBuilder WithContextualKeywords(IdentifierTerminal identifier, IEnumerable<string> keywords)
        {
            ArgumentNullException.ThrowIfNull(identifier);
            ArgumentNullException.ThrowIfNull(keywords);
            _contextualIdentifier = (IdentifierTerminal)AddTerminalBody(identifier);
            _contextualKeywords = new HashSet<string>(keywords, _keywordIgnoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
            return this;
        }

        public GrammarBuilder WithKeywordPolicy(bool wholeWord = false, bool ignoreCase = false)
        {
            if (_keywordTerminals.Count > 0)
            {
                throw new InvalidOperationException(
                    "Keyword policy must be configured before adding string-based productions.");
            }

            _keywordWholeWord = wholeWord;
            _keywordIgnoreCase = ignoreCase;
            return this;
        }

        /// <summary>
        /// Declares operator precedence and associativity for one precedence level.
        /// Later calls have higher precedence.
        /// </summary>
        public GrammarBuilder Precedence(Assoc associativity, params object[] terminals)
        {
            if (terminals == null || terminals.Length == 0)
            {
                throw new ArgumentException("At least one terminal must be specified.", nameof(terminals));
            }

            _precedenceLevel++;
            foreach (var terminal in terminals)
            {
                var terminalName = ResolveTerminalName(terminal);
                _precedenceByTerminalName[terminalName] = new PrecedenceRule(_precedenceLevel, associativity);
            }

            return this;
        }

        /// <summary>
        /// Adds a local shift/reduce resolution for a specific reduced non-terminal and lookahead terminal.
        /// </summary>
        public GrammarBuilder OnShiftReduce(string nonTerminalName, string lookahead, Resolve resolution)
        {
            if (string.IsNullOrWhiteSpace(nonTerminalName))
            {
                throw new ArgumentException("Non-terminal name must be specified.", nameof(nonTerminalName));
            }

            if (string.IsNullOrWhiteSpace(lookahead))
            {
                throw new ArgumentException("Lookahead terminal name must be specified.", nameof(lookahead));
            }

            _shiftReduceResolutions[BuildShiftReduceRuleKey(nonTerminalName, lookahead)] = resolution;
            return this;
        }

        /// <summary>Rejects unresolved shift/reduce and reduce/reduce conflicts when compiling the grammar.</summary>
        public GrammarBuilder WithStrictConflicts(bool enabled = true)
        {
            _strictConflicts = enabled;
            return this;
        }

        public Grammar BuildGrammar(Enum root) => BuildGrammar(GetEnumSymbolName(root));

        public Grammar BuildGrammar(INonTerminal root)
        {
            ArgumentNullException.ThrowIfNull(root);
            return BuildGrammar(root.Name);
        }

        public Grammar BuildGrammar(string? rootProductionName = null)
        {
            ValidateRepetitions();
            var root = GetRootNonTerminal(rootProductionName);
            // The augmented start rule is compiler-owned and never appears in the parse tree.
            var startName = "__dslkit_start";
            while (_nonTerminals.ContainsKey(startName) || _terminals.ContainsKey(startName))
                startName += "_";
            var start = new NonTerminal(startName);
            var augmentedProductions = new List<Production>(_productions)
            {
                new Production(start, [root])
            };
            var ruleSets = new ItemSetsBuilder(augmentedProductions, start).Build().ToList();
            OnRuleSetCreated?.Invoke(ruleSets);

            var translationTable = TranslationTableBuilder.Build(ruleSets);
            OnTranslationTableCreated?.Invoke(translationTable);

            var exProductions = ExtendedGrammarBuilder.Build(translationTable).ToList();
            OnExtendedGrammarCreated?.Invoke(exProductions);

            var firsts = new FirstsCalculator(exProductions).Calculate();
            OnFirstsCreated?.Invoke(firsts);

            var follows = new FollowCalculator(start, _eof, exProductions, firsts).Calculate();
            OnFollowsCreated?.Invoke(follows);

            var actionAndGotoTable = new ActionAndGotoTableBuilder(
                    start,
                    _eof,
                    exProductions,
                    follows,
                    ruleSets,
                    translationTable,
                    _precedenceByTerminalName,
                    _shiftReduceResolutions,
                    OnReductionStep0,
                    OnReductionStep1)
                .Build();

            if (_strictConflicts)
            {
                var unresolved = actionAndGotoTable.Conflicts.Where(conflict => conflict.Resolution == null).ToList();
                if (unresolved.Count != 0)
                    throw new GrammarConflictException(unresolved);
            }

            var astBindings = new AstBindings(_productionAstBindings, _nonTerminalAstBindings);

            return new Grammar(_name,
                root,
                _terminals.Values,
                _nonTerminals.Values.AsEnumerable(),
                _productions,
                exProductions,
                firsts,
                follows,
                ruleSets,
                translationTable,
                actionAndGotoTable,
                _eof,
                astBindings)
            {
                ContextualKeywords = _contextualIdentifier is null || _contextualKeywords is null
                    ? null
                    : new System.Collections.ObjectModel.ReadOnlyDictionary<KeywordTerminal, IdentifierTerminal>(
                        _terminals.Values.OfType<KeywordTerminal>()
                            .Where(keyword => _contextualKeywords.Contains(keyword.Name))
                            .ToDictionary(keyword => keyword, _ => _contextualIdentifier))
            };
        }

        private INonTerminal GetRootNonTerminal(string? rootProductionName)
        {
            INonTerminal? root;
            if (!string.IsNullOrEmpty(rootProductionName))
            {
                root = _productions.FirstOrDefault(i => i.LeftNonTerminal.Name == rootProductionName)?.LeftNonTerminal;
            }
            else
            {
                // Inline repetitions are materialized before the containing production.
                // They must not become the implicit start symbol.
                root = _productions.FirstOrDefault(production =>
                    !_generatedRepetitionNames.Contains(production.LeftNonTerminal.Name))?.LeftNonTerminal;
            }

            if (root is null)
            {
                throw new InvalidOperationException($"Root non-terminal '{rootProductionName}' was not found.");
            }

            return root;
        }

        public GrammarRuleBuilder Rule(string ruleName)
        {
            if (string.IsNullOrWhiteSpace(ruleName))
                throw new ArgumentException("Rule name must be specified.", nameof(ruleName));

            return new GrammarRuleBuilder(this, GetOrAddNonTerminal(ruleName));
        }

        public GrammarRuleBuilder Rule(Enum symbol) => Rule(GetEnumSymbolName(symbol));

        public GrammarRuleBuilder Rule(INonTerminal symbol)
        {
            ArgumentNullException.ThrowIfNull(symbol);
            return new GrammarRuleBuilder(this, AddNonTerminal(symbol));
        }

        internal IReadOnlyList<Production> Define(INonTerminal symbol, object[] terms)
        {
            var productions = new ProductionBuilder(this).Define(AddNonTerminal(symbol), terms);
            foreach (var production in productions)
                _productions.Add(production);
            return productions;
        }

        internal GrammarBuilder BindAst(Production production, AstNodeBinding binding)
        {
            _productionAstBindings[production] = binding;
            return this;
        }

        internal GrammarBuilder BindAst(INonTerminal nonTerminal, AstNodeBinding binding)
        {
            var normalizedNonTerminal = AddNonTerminal(nonTerminal);
            _nonTerminalAstBindings[normalizedNonTerminal] = binding;
            return this;
        }

        public GrammarBuilder WithEof(IEofTerminal eof)
        {
            _eof = eof;
            return this;
        }

        public GrammarBuilder WithOnRuleSetCreated(RuleSetCreated evt)
        {
            OnRuleSetCreated += evt;
            return this;
        }

        public GrammarBuilder WithOnTranslationTableCreated(TranslationTableCreated evt)
        {
            OnTranslationTableCreated += evt;
            return this;
        }

        public GrammarBuilder WithOnExtendedGrammarCreated(ExtendedGrammarCreated evt)
        {
            OnExtendedGrammarCreated += evt;
            return this;
        }

        public GrammarBuilder WithOnFirstsCreated(FirstsCreated firstsCreated)
        {
            OnFirstsCreated += firstsCreated;
            return this;
        }

        public GrammarBuilder WithOnFollowsCreated(FollowsCreated followsCreated)
        {
            OnFollowsCreated += followsCreated;
            return this;
        }

        public GrammarBuilder WithOnReductionStep0(ReductionStep0 reductionStep0)
        {
            OnReductionStep0 += reductionStep0;
            return this;
        }

        public GrammarBuilder WithOnReductionStep1(ReductionStep1 reductionStep1)
        {
            OnReductionStep1 += reductionStep1;
            return this;
        }

        public GrammarBuilder AddProductionFromString(string productionDefinition)
        {
            var production = productionDefinition.Split('→');
            if (production.Length != 2)
            {
                throw new ArgumentException($"{productionDefinition} should be in form A→zxcA with → as delimiter");
            }

            var left = production[0].Trim();
            if (left.StartsWith("<") && left.EndsWith(">"))
            {
                left = left.Substring(1, left.Length - 2);
            }

            var rule = Rule(left);
            var definition = new List<ITerm>();

            foreach (var item in production[1].Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (item == "ε")
                {
                    definition.Add(Empty);
                    continue;
                }

                if (item.StartsWith("<") && item.EndsWith(">"))
                {
                    var ntName = item.Substring(1, item.Length - 2);
                    definition.Add(ntName.AsNonTerminal());
                    continue;
                }

                if (char.IsUpper(item[0]))
                {
                    definition.Add(item.AsNonTerminal());
                    continue;
                }

                definition.Add(GetOrAddKeywordTerminal(item));
            }

            rule.CanBe(definition.ToArray());
            return this;
        }

        public GrammarBuilder AddProductionsFromString(string productions, string[]? delimiters = null)
        {
            if (delimiters == null)
            {
                delimiters = new[] { Environment.NewLine, ";" };
            }

            var lines = productions.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                AddProductionFromString(line);
            }

            return this;
        }

        internal INonTerminal MaterializeRepetition(RepetitionRulePattern pattern, Action<Production, RepetitionProductionKind>? bind = null)
        {
            if (_inlineRepetitions.TryGetValue(pattern, out var existing))
            {
                return existing;
            }

            string name;
            do
            {
                name = $"__dslkit_repeat_{++_nextRepetitionId}";
            }
            while (_nonTerminals.ContainsKey(name));

            var repeated = GetOrAddNonTerminal(name);
            _inlineRepetitions.Add(pattern, repeated);
            _generatedRepetitionNames.Add(name);

            DefineRepetition(repeated, pattern, bind);

            return repeated;
        }

        internal IReadOnlyList<Production> DefineRepetition(INonTerminal list, RepetitionRulePattern pattern, Action<Production, RepetitionProductionKind>? bind = null)
        {
            ArgumentNullException.ThrowIfNull(pattern);
            _repetitions.Add(pattern);
            var alternatives = new List<Production>();

            void Add(object[] terms, RepetitionProductionKind kind)
            {
                var defined = Define(list, terms);
                alternatives.AddRange(defined);
                if (bind != null)
                    foreach (var production in defined)
                        bind(production, kind);
            }

            if (pattern.MinimumOccurrences == 0)
            {
                Add([Empty], RepetitionProductionKind.Empty);
                if (pattern.Delimiter != null)
                {
                    // A nullable list cannot be the prefix of a delimited item.
                    var nonEmptyList = MaterializeRepetition(new RepetitionRulePattern(1, pattern.Terms, pattern.Delimiter), bind);
                    Add([nonEmptyList], RepetitionProductionKind.Forward);
                    return alternatives;
                }
            }
            else
            {
                Add(pattern.Terms, RepetitionProductionKind.Single);
            }

            var sequence = new RulePattern(pattern.Terms);
            Add(pattern.Delimiter == null
                ? [list, sequence]
                : [list, pattern.Delimiter, sequence], RepetitionProductionKind.Append);
            return alternatives;
        }

        private void ValidateRepetitions()
        {
            if (_repetitions.Count == 0)
                return;

            var nullable = new HashSet<string>(StringComparer.Ordinal);
            bool updated;
            do
            {
                updated = false;
                foreach (var production in _productions)
                {
                    if (production.ProductionDefinition.All(term =>
                            term is IEmptyTerm || term is INonTerminal nonTerminal && nullable.Contains(nonTerminal.DictionaryKey)))
                        updated |= nullable.Add(production.LeftNonTerminal.DictionaryKey);
                }
            } while (updated);

            bool IsNullable(object term) => term switch
            {
                INonTerminal nonTerminal => nullable.Contains(nonTerminal.DictionaryKey),
                Enum symbol => nullable.Contains(GetEnumSymbolName(symbol)),
                _ => false
            };

            foreach (var pattern in _repetitions)
            {
                if (RepetitionRulePattern.CanMatchEmpty(pattern.Terms, IsNullable))
                    throw new InvalidOperationException("Repeated sequence can derive an empty production.");
                if (pattern.Delimiter != null && RepetitionRulePattern.CanMatchEmptyTerm(pattern.Delimiter, IsNullable))
                    throw new InvalidOperationException("Repetition separator can derive an empty production.");
            }
        }

        internal ITerminal CreateKeywordTerminal(string keyword)
        {
            if (keyword == null)
            {
                throw new ArgumentNullException(nameof(keyword));
            }

            if (keyword.Length == 0)
            {
                throw new ArgumentException("Keyword must not be empty.", nameof(keyword));
            }

            var shouldApplyKeywordPolicy = ShouldApplyKeywordPolicy(keyword);
            return new KeywordTerminal(
                keyword,
                wholeWord: shouldApplyKeywordPolicy && _keywordWholeWord,
                ignoreCase: shouldApplyKeywordPolicy && _keywordIgnoreCase);
        }

        private static bool ShouldApplyKeywordPolicy(string keyword)
        {
            foreach (var ch in keyword)
            {
                if (char.IsLetterOrDigit(ch) || ch == '_')
                {
                    return true;
                }
            }

            return false;
        }

        private static string ResolveTerminalName(object terminal)
        {
            switch (terminal)
            {
                case string terminalName when !string.IsNullOrWhiteSpace(terminalName):
                    return terminalName.Trim();
                case ITerminal terminalValue:
                    return terminalValue.Name;
                default:
                    throw new ArgumentException("Terminal must be a string or ITerminal instance.", nameof(terminal));
            }
        }

        private static string BuildShiftReduceRuleKey(string nonTerminalName, string lookahead)
        {
            return $"{nonTerminalName.Trim()}\u001f{lookahead.Trim()}";
        }

        #region Events

        public delegate void RuleSetCreated(IReadOnlyList<RuleSet> ruleSets);

        public event RuleSetCreated? OnRuleSetCreated;

        public delegate void TranslationTableCreated(TranslationTable translationTable);

        public event TranslationTableCreated? OnTranslationTableCreated;

        public delegate void ExtendedGrammarCreated(IReadOnlyList<ExProduction> exProductions);

        public event ExtendedGrammarCreated? OnExtendedGrammarCreated;

        public delegate void FirstsCreated(IReadOnlyDictionary<IExNonTerminal, IReadOnlyCollection<ITerm>> firsts);

        public event FirstsCreated? OnFirstsCreated;

        public delegate void FollowsCreated(IReadOnlyDictionary<IExNonTerminal, IReadOnlyCollection<ITerm>> follows);

        public event FollowsCreated? OnFollowsCreated;

        public delegate void ReductionStep0(IReadOnlyDictionary<ExProduction, IReadOnlyCollection<ITerm>> rule2FollowSet);

        public event ReductionStep0? OnReductionStep0;

        public delegate void ReductionStep1(IEnumerable<ActionAndGotoTableBuilder.MergedRow> mergedRows);

        public event ReductionStep1? OnReductionStep1;

        #endregion
    }
}
