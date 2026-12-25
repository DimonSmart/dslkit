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

        public INonTerminal GetOrAddNonTerminal(string nonTerminalName)
        {
            if (_nonTerminals.TryGetValue(nonTerminalName, out var existingNonTerminal))
            {
                return existingNonTerminal;
            }

            var nonTerminal = new NonTerminal(nonTerminalName);
            _nonTerminals[nonTerminalName] = nonTerminal;
            return nonTerminal;
        }

        public INonTerminal AddNonTerminal(INonTerminal nonTerminal)
        {
            if (_nonTerminals.TryGetValue(nonTerminal.DictionaryKey, out var existingNonTerminal))
            {
                return existingNonTerminal;
            }

            _nonTerminals[nonTerminal.DictionaryKey] = nonTerminal;
            return nonTerminal;
        }

        public NonTerminalBindingBuilder NT(string nonTerminalName)
        {
            var nonTerminal = GetOrAddNonTerminal(nonTerminalName);
            return new NonTerminalBindingBuilder(this, nonTerminal);
        }

        public GrammarBuilder AddTerminal(ITerminal terminal)
        {
            AddTerminalBody(terminal);
            return this;
        }

        public ITerminal AddTerminalBody(ITerminal terminal)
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
                    exProductions,
                    follows,
                    ruleSets,
                    translationTable,
                    _precedenceByTerminalName,
                    _shiftReduceResolutions,
                    OnReductionStep0,
                    OnReductionStep1)
                .Build();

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
                astBindings);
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

        public void AddProduction(Production production)
        {
            _productions.Add(production);
        }

        public ProductionBuilder Prod(string ruleName)
        {
            return new ProductionBuilder(this, ruleName);
        }

        public ProductionBuilder Prod(INonTerminal nonTerminal)
        {
            if (nonTerminal == null)
            {
                throw new ArgumentNullException(nameof(nonTerminal));
            }

            return Prod(nonTerminal.Name);
        }

        public GrammarRuleBuilder Rule(string ruleName)
        {
            if (string.IsNullOrWhiteSpace(ruleName))
            {
                throw new ArgumentException("Rule name must be specified.", nameof(ruleName));
            }

            return new GrammarRuleBuilder(this, ruleName);
        }

        public GrammarRuleBuilder Rule(INonTerminal nonTerminal)
        {
            if (nonTerminal == null)
            {
                throw new ArgumentNullException(nameof(nonTerminal));
            }

            return Rule(nonTerminal.Name);
        }

        public RulePattern Seq(params object[] terms)
        {
            return new RulePattern(terms);
        }

        /// <summary>
        /// Represents an optional sequence inside a production.
        /// Alternatives are expanded directly, without synthetic non-terminals.
        /// Example: Rule("Start").CanBe("a", Optional("b"), "c") defines "a c" and "a b c".
        /// </summary>
        public OptionalRulePattern Optional(params object[] terms)
        {
            return new OptionalRulePattern(terms);
        }

        /// <summary>
        /// Defines alternatives inside a production, without generating additional non-terminals.
        /// Use Seq(...) for an alternative containing multiple terms.
        /// </summary>
        public ChoiceRulePattern Choice(params object[] alternatives)
        {
            return new ChoiceRulePattern(alternatives);
        }

        /// <summary>
        /// Matches zero or more occurrences of a non-empty sequence inside a production.
        /// An internal recursive non-terminal is generated when the pattern is used.
        /// </summary>
        public RepetitionRulePattern Many(params object[] terms)
        {
            return new RepetitionRulePattern(0, terms);
        }

        /// <summary>
        /// Matches one or more occurrences of a non-empty sequence inside a production.
        /// </summary>
        public RepetitionRulePattern OneOrMore(params object[] terms)
        {
            return new RepetitionRulePattern(1, terms);
        }

        /// <summary>
        /// Matches one or more items separated by a delimiter inside a production.
        /// The delimiter comes first, matching Rule(...).SeparatedBy(delimiter, item).
        /// Wrap in Optional(...) to permit an empty list.
        /// </summary>
        public RepetitionRulePattern SeparatedBy(object delimiter, object item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (delimiter == null)
            {
                throw new ArgumentNullException(nameof(delimiter));
            }

            return new RepetitionRulePattern(1, new[] { item }, delimiter);
        }

        public ProductionBuilder AddProduction(string ruleName)
        {
            return new ProductionBuilder(this, ruleName);
        }

        public GrammarBuilder OneOf(string ruleName, params object[] alternatives)
        {
            return Rule(ruleName).OneOf(alternatives).Done();
        }

        public GrammarBuilder OneOf(INonTerminal nonTerminal, params object[] alternatives)
        {
            return Rule(nonTerminal).OneOf(alternatives).Done();
        }

        public GrammarBuilder Keywords(string ruleName, params string[] keywords)
        {
            return Rule(ruleName).Keywords(keywords).Done();
        }

        public GrammarBuilder Keywords(INonTerminal nonTerminal, params string[] keywords)
        {
            return Rule(nonTerminal).Keywords(keywords).Done();
        }

        /// <summary>
        /// Defines an optional production.
        /// Example: Opt("WhereOpt", whereClause) creates:
        /// WhereOpt -> Empty | whereClause
        /// </summary>
        public GrammarBuilder Opt(string optionalNonTerminalName, params object[] terms)
        {
            if (string.IsNullOrWhiteSpace(optionalNonTerminalName))
            {
                throw new ArgumentException("Non-terminal name must be specified.", nameof(optionalNonTerminalName));
            }

            if (terms == null || terms.Length == 0)
            {
                throw new ArgumentException("At least one term must be specified.", nameof(terms));
            }

            Prod(optionalNonTerminalName).Is(Empty);
            Prod(optionalNonTerminalName).Is(terms);
            return this;
        }

        /// <summary>
        /// Defines an optional production for the provided non-terminal.
        /// Example: Opt(whereOpt, whereClause) creates:
        /// WhereOpt -> Empty | whereClause
        /// </summary>
        public GrammarBuilder Opt(INonTerminal optionalNonTerminal, params object[] terms)
        {
            if (optionalNonTerminal == null)
            {
                throw new ArgumentNullException(nameof(optionalNonTerminal));
            }

            return Opt(optionalNonTerminal.Name, terms);
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(string listNonTerminalName, INonTerminal repeatedNonTerminal, ITerminal delimiter)
        {
            var listNonTerminal = GetRequiredListNonTerminal(listNonTerminalName);
            return Star(listNonTerminal, repeatedNonTerminal, delimiter);
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(string listNonTerminalName, ITerminal repeatedTerminal, ITerminal delimiter)
        {
            var listNonTerminal = GetRequiredListNonTerminal(listNonTerminalName);
            return Star(listNonTerminal, repeatedTerminal, delimiter);
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(string listNonTerminalName, INonTerminal repeatedNonTerminal, string delimiter)
        {
            var listNonTerminal = GetRequiredListNonTerminal(listNonTerminalName);
            return Star(listNonTerminal, repeatedNonTerminal, CreateDelimiterTerminal(delimiter));
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(string listNonTerminalName, ITerminal repeatedTerminal, string delimiter)
        {
            var listNonTerminal = GetRequiredListNonTerminal(listNonTerminalName);
            return Star(listNonTerminal, repeatedTerminal, CreateDelimiterTerminal(delimiter));
        }

        /// <summary>
        /// Defines a "zero or more" list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | List Item
        /// </summary>
        public GrammarBuilder Star(INonTerminal listNonTerminal, INonTerminal repeatedNonTerminal)
        {
            return AddStarWithoutDelimiter(listNonTerminal, repeatedNonTerminal);
        }

        /// <summary>
        /// Defines a "zero or more" list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | List Item
        /// </summary>
        public GrammarBuilder Star(INonTerminal listNonTerminal, ITerminal repeatedTerminal)
        {
            return AddStarWithoutDelimiter(listNonTerminal, repeatedTerminal);
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(INonTerminal listNonTerminal, INonTerminal repeatedNonTerminal, ITerminal delimiter)
        {
            return AddStarWithDelimiter(listNonTerminal, repeatedNonTerminal, delimiter);
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(INonTerminal listNonTerminal, ITerminal repeatedTerminal, ITerminal delimiter)
        {
            return AddStarWithDelimiter(listNonTerminal, repeatedTerminal, delimiter);
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(INonTerminal listNonTerminal, INonTerminal repeatedNonTerminal, string delimiter)
        {
            return AddStarWithDelimiter(listNonTerminal, repeatedNonTerminal, CreateDelimiterTerminal(delimiter));
        }

        /// <summary>
        /// Defines a "zero or more" delimited list production, similar to Irony's MakeStarRule.
        /// Example: List -> Empty | NonEmptyList; NonEmptyList -> Item | NonEmptyList Delimiter Item
        /// </summary>
        public GrammarBuilder Star(INonTerminal listNonTerminal, ITerminal repeatedTerminal, string delimiter)
        {
            return AddStarWithDelimiter(listNonTerminal, repeatedTerminal, CreateDelimiterTerminal(delimiter));
        }

        public GrammarBuilder Plus(string listNonTerminalName, object repeatedTerm)
        {
            var listNonTerminal = GetRequiredListNonTerminal(listNonTerminalName);
            return Plus(listNonTerminal, repeatedTerm);
        }

        public GrammarBuilder Plus(INonTerminal listNonTerminal, object repeatedTerm)
        {
            if (listNonTerminal == null)
            {
                throw new ArgumentNullException(nameof(listNonTerminal));
            }

            if (repeatedTerm == null)
            {
                throw new ArgumentNullException(nameof(repeatedTerm));
            }

            DefineRepetition(listNonTerminal, new RepetitionRulePattern(1, [repeatedTerm]));
            return this;
        }

        public GrammarBuilder SeparatedBy(string listNonTerminalName, object repeatedTerm, object delimiter)
        {
            var listNonTerminal = GetRequiredListNonTerminal(listNonTerminalName);
            return SeparatedBy(listNonTerminal, repeatedTerm, delimiter);
        }

        public GrammarBuilder SeparatedBy(INonTerminal listNonTerminal, object repeatedTerm, object delimiter)
        {
            if (listNonTerminal == null)
            {
                throw new ArgumentNullException(nameof(listNonTerminal));
            }

            if (repeatedTerm == null)
            {
                throw new ArgumentNullException(nameof(repeatedTerm));
            }

            if (delimiter == null)
            {
                throw new ArgumentNullException(nameof(delimiter));
            }

            DefineRepetition(listNonTerminal, new RepetitionRulePattern(1, [repeatedTerm], delimiter));
            return this;
        }

        public GrammarBuilder BindAst(INonTerminal nonTerminal, Type astType)
        {
            return BindAst(nonTerminal, new AstNodeBinding(astType));
        }

        public GrammarBuilder BindAst<TAst>(INonTerminal nonTerminal)
            where TAst : IAstNode
        {
            return BindAst(nonTerminal, typeof(TAst));
        }

        public GrammarBuilder BindAst(INonTerminal nonTerminal, Func<AstBuildContext, IAstNode> factory)
        {
            return BindAst(nonTerminal, new AstNodeBinding(factory));
        }

        public GrammarBuilder BindAst(Production production, Type astType)
        {
            return BindAst(production, new AstNodeBinding(astType));
        }

        public GrammarBuilder BindAst<TAst>(Production production)
            where TAst : IAstNode
        {
            return BindAst(production, typeof(TAst));
        }

        public GrammarBuilder BindAst(Production production, Func<AstBuildContext, IAstNode> factory)
        {
            return BindAst(production, new AstNodeBinding(factory));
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

            var productionBuilder = AddProduction(left);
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

            productionBuilder.Define(definition.ToArray()).Done();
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

        internal INonTerminal MaterializeRepetition(RepetitionRulePattern pattern)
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

            DefineRepetition(repeated, pattern);

            return repeated;
        }

        private INonTerminal GetRequiredListNonTerminal(string listNonTerminalName)
        {
            if (string.IsNullOrWhiteSpace(listNonTerminalName))
            {
                throw new ArgumentException("Non-terminal name must be specified.", nameof(listNonTerminalName));
            }

            return GetOrAddNonTerminal(listNonTerminalName);
        }

        private GrammarBuilder AddStarWithoutDelimiter(INonTerminal listNonTerminal, ITerm repeatedTerm)
        {
            DefineRepetition(listNonTerminal, new RepetitionRulePattern(0, [repeatedTerm]));
            return this;
        }

        private GrammarBuilder AddStarWithDelimiter(INonTerminal listNonTerminal, ITerm repeatedTerm, ITerminal delimiter)
        {
            DefineRepetition(listNonTerminal, new RepetitionRulePattern(0, [repeatedTerm], delimiter));
            return this;
        }

        private void DefineRepetition(INonTerminal list, RepetitionRulePattern pattern)
        {
            _repetitions.Add(pattern);
            if (pattern.MinimumOccurrences == 0)
            {
                Prod(list).Is(Empty);
                if (pattern.Delimiter != null)
                {
                    // A nullable list cannot be the prefix of a delimited item.
                    var nonEmptyList = MaterializeRepetition(new RepetitionRulePattern(1, pattern.Terms, pattern.Delimiter));
                    Prod(list).Is(nonEmptyList);
                    return;
                }
            }
            else
            {
                Prod(list).Is(pattern.Terms);
            }

            if (pattern.Delimiter == null)
                Prod(list).Is(list, new RulePattern(pattern.Terms));
            else
                Prod(list).Is(list, pattern.Delimiter, new RulePattern(pattern.Terms));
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

            bool IsNullable(object term) =>
                term is INonTerminal nonTerminal && nullable.Contains(nonTerminal.DictionaryKey);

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

        private ITerminal CreateDelimiterTerminal(string delimiter)
        {
            return CreateKeywordTerminal(delimiter);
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
