# DSLKIT

DSLKIT is a .NET parser toolkit for building and running LR-family parsers.
The implementation in this repository was originally aligned with the tutorial by Stephen Jackson and then extended with tests and visualizers.

## Documentation

- Documentation index: [docs/README.md](docs/README.md)
- Cleaned and corrected tutorial: [docs/lalr1-tutorial-cleaned.md](docs/lalr1-tutorial-cleaned.md)
- INI example mini-docs: [Examples/DSLKIT.GrammarExamples.Ini/docs/README.md](Examples/DSLKIT.GrammarExamples.Ini/docs/README.md)

## Implementation Status

The following tutorial stages are implemented in code and covered by tests:

- [x] Grammar and production model
- [x] Lexer and token stream
- [x] Item set construction
- [x] Translation (transition) table generation
- [x] Extended grammar generation
- [x] FIRST set calculation
- [x] FOLLOW set calculation
- [x] Action/Goto table generation
- [x] Shift-reduce syntax parsing
- [x] Parse tree / AST helpers
- [x] Text and Graphviz visualizers

Key test suites:

- `DSLKIT.Test/ParserTests/SetBuilderTests.cs`
- `DSLKIT.Test/ParserTests/ActionAndGotoTableBuilderTests.cs`
- `DSLKIT.Test/ParserTests/FirstsCalculatorTests.cs`
- `DSLKIT.Test/ParserTests/FollowCalculatorTests.cs`
- `DSLKIT.Test/ParserTests/SyntaxParserTests.cs`

## Declaring a Grammar in C#

Use named rules as ordinary C# values. No separate start production or textual
grammar parser is required.

```csharp
using DSLKIT.Terminals;
using static DSLKIT.Terminals.GrammarPatterns;

var gb = new GrammarBuilder();
var select = gb.Rule("Select");
var expression = gb.Rule("Expression");
var table = gb.Rule("Table");

select.CanBe("SELECT", Optional(Choice("ALL", "DISTINCT")),
    SeparatedBy(",", expression), Optional("FROM", table));
expression.CanBe("x");
table.CanBe("t");

var grammar = gb.BuildGrammar(select);
```

- `CanBe(...).Or(...)` declares alternative sequences. `OneOf([a, b], [c], [])`
  accepts C# collection expressions for alternative sequences; `[]` means epsilon.
  Use `Seq(...)` for multi-term patterns inside a sequence or choice.
- `KeywordChoice("ASC DESC")` is a choice of whitespace-separated keywords;
  `Parens(...)` encloses a sequence in ordinary parentheses. Both lower into
  ordinary productions without extra parse-tree nodes.
- `Choice(...)` and `Optional(...)` expand directly into productions, preserving
  the authored parse-tree structure. Prefer reusable named rules for large
  independent combinations to avoid exponential expansion.
- `Many(...)`, `OneOrMore(...)`, and `SeparatedBy(delimiter, item, minimumOccurrences: 0/1)`
  define repetitions. Inline repetitions materialize an internal recursive rule;
  `items.Repeat(SeparatedBy(",", item))` defines a named list. Repeated items and
  separators must not be nullable.
- `rule.Ast<Node>()` binds a default AST node type to a rule.
  `rule.CanBe(...).As<Node>().Or(...)` binds only the first alternative,
  including all its expanded productions.
- `BuildGrammar(rule)` accepts any authored rule, including recursive rules and
  rules with an empty alternative. The augmented start rule is internal.

For larger grammars, a strongly typed enum catalog allows modules to
refer to rules without repeated string names. See the SQL example's
`SqlRule` catalog:

```csharp
gb.Rule(OrderItem).CanBe(Expression, Optional(Choice("ASC", "DESC")));
gb.Rule(OrderItemList).Repeat(SeparatedBy(",", OrderItem));
```

For unambiguous grammars, enable `gb.WithStrictConflicts()` to fail compilation
on any unresolved shift/reduce or reduce/reduce conflict. Explicit precedence
and local conflict resolutions still work. The SQL demonstration intentionally
reports its remaining conflicts rather than treating all of them as fatal.

## Build And Test

```powershell
dotnet build DSLKIT.sln
dotnet test DSLKIT.sln
```

## Solution Layout

- `DSLKIT/` - core lexer/parser implementation
- `DSLKIT.Test/` - unit tests
- `DSLKIT.Visualizers/` - table/state visualizers and exporters
