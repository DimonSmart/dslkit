# DslKit — small languages, native C#

[![Build and Test](https://github.com/DimonSmart/DslKit/actions/workflows/build.yml/badge.svg?branch=master)](https://github.com/DimonSmart/DslKit/actions/workflows/build.yml) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) [![License: GPL v3](https://img.shields.io/badge/license-GPL%20v3-blue)](LICENSE)

**Build a domain-specific language inside your .NET application, with its grammar written directly in C#.** No separate grammar files, code generation, or parser-generator CLI. Define the syntax with ordinary C# expressions and get a lexer, LR parser, parse tree and optional typed AST.

[**Try the interactive demo in your browser →**](https://dimonsmart.github.io/dslkit/)

Imagine your application needs a little command language:

```text
copy draft, notes to archive force
```

The grammar is one line:

```csharp
command.CanBe("copy", SeparatedBy(",", name), "to", name, Optional("force"));
```

That reads like EBNF, but it is real C#. You can reuse rules, factor shared fragments, use strongly typed rule names and attach your own AST types.

## Why DslKit?

- **Embedded DSLs:** commands, expressions, filters, configuration formats, and compact query languages in your application.
- **Readable grammars:** sequences, choices, optional parts, repetition and precedence expressed in normal C#.
- **From text to meaning:** configurable terminals, LR-family parsing, parse trees and typed AST bindings for your own business logic.
- **Scale when needed:** use small local rules or split a larger grammar into C# modules. The SQL formatter is a non-trivial, working example.
- **Inspect, don't guess:** parser errors, conflict diagnostics, FIRST/FOLLOW sets, LR states and Action/Goto tables; text and Graphviz visualizers.
- **Small integration surface:** the core targets .NET 10 and has no external package dependencies. The visualizer and examples are separate projects.

## Quick start

Reference the core project in a .NET 10 application:

```sh
git clone https://github.com/DimonSmart/DslKit.git
dotnet new console -n CopyDsl -f net10.0
dotnet add CopyDsl/CopyDsl.csproj reference DslKit/DSLKIT/DSLKIT.csproj
```

Replace `CopyDsl/Program.cs` with this complete example:

```csharp
using DSLKIT.Lexer;
using DSLKIT.Parser;
using DSLKIT.Terminals;
using static DSLKIT.Terminals.GrammarPatterns;

var gb = new GrammarBuilder()
    .WithKeywordPolicy(wholeWord: true, ignoreCase: true)
    .WithStrictConflicts()
    .AddTerminal(new SpaceTerminal());
var name = new IdentifierTerminal();
var command = gb.Rule("Command");
command.CanBe("copy", SeparatedBy(",", name), "to", name, Optional("force"));
var grammar = gb.BuildGrammar(command);

var settings = new LexerSettings();
foreach (var terminal in grammar.Terminals)
    settings.Add(terminal);

var lexer = new Lexer(settings);
var tokens = lexer.GetTokens(new StringSourceStream("copy draft, notes to archive force"))
    .Where(token => token.Terminal.Flags != TermFlags.Space);
var result = new SyntaxParser(grammar).Parse(tokens);
Console.WriteLine(result.IsSuccess); // True
```

Run `dotnet run --project CopyDsl`. The example recognizes a comma-separated list of names, a destination, and an optional `force` keyword. It parses but does not execute the command; your application decides what the parse tree or AST means.

## A grammar vocabulary that stays small

| Construct | Meaning |
| --- | --- |
| `rule.CanBe(a, b).Or(c)` | Sequence with alternatives |
| `rule.OneOf([a, b], [c], [])` | Alternative sequences; `[]` is epsilon |
| `Choice(a, b)`, `Seq(a, b)` | Choice and sequence inside a larger pattern |
| `Optional(a, b)` | Optional sequence |
| `KeywordChoice("ASC DESC")`, `Parens(expr)` | Keyword alternatives and parentheses |
| `Many(item)`, `OneOrMore(item)` | Zero or more / one or more |
| `SeparatedBy(",", item)` | Delimited list; optional minimum occurrence count (0 or 1) |
| `list.Repeat(SeparatedBy(",", item))` | Named list rule |
| `list.Repeat<MyItem>(SeparatedBy(",", item))` | Named list rule with a flat typed AST list |
| `rule.Ast<MyNode>()` | Default AST binding for a rule |
| `rule.CanBe(a).As<MyNode>().Or(b)` | AST binding for one authored alternative |

`Choice`, `Optional`, `KeywordChoice` and `Parens` lower to ordinary productions without adding synthetic parse-tree nodes. Inline repeats use internal recursive rules; repeated items and separators must not be nullable. For large independent combinations, prefer named rules rather than expanding every possible combination.

`BuildGrammar(rule)` can select any authored start rule, including recursive or nullable rules; the augmented start rule is internal. `WithStrictConflicts()` rejects unresolved parser conflicts while preserving explicit precedence and conflict resolutions.

## Real examples

| Example | What it demonstrates |
| --- | --- |
| [Arithmetic expressions](Examples/DSLKIT.GrammarExamples/ExpressionGrammarExample.cs) | Assignments, recursive expression grammar, precedence, typed AST and evaluation |
| [INI configuration](Examples/DSLKIT.GrammarExamples.Ini/IniGrammarExample.cs) | Line-oriented grammar, typed values, explicit recovery of a missing `=` and diagnostics ([walkthrough](Examples/DSLKIT.GrammarExamples.Ini/docs/README.md)) |
| [SQL formatter](Examples/DSLKIT.GrammarExamples.MsSql/ModernMsSqlFormatter.cs) | Modular SQL Server and Snowflake syntax, grammar-aware formatting, batch processing and preservation of comments ([notes](Examples/DSLKIT.GrammarExamples.MsSql/docs/README.md)) |

For example, these are real declarations from [the SQL expression grammar](Examples/DSLKIT.GrammarExamples.MsSql/MsSqlExpressionGrammar.cs), using a shared enum of rule names:

```csharp
gb.Rule(OrderItemList).Repeat(SeparatedBy(",", OrderItem));
gb.Rule(OrderItem).CanBe(Expression, Optional(Choice("ASC", "DESC")));
gb.Rule(BooleanOrExpression).Repeat(SeparatedBy("OR", BooleanAndExpression));
```

The SQL example is a formatter and grammar demonstration, not a fully conformant SQL engine. It intentionally reports remaining parser conflicts instead of hiding them.

The [browser demo](https://dimonsmart.github.io/dslkit/) lets you explore grammar examples, parse trees, ASTs and parser tables, and try the SQL formatter without installing anything.

## Development and further reading

```sh
dotnet build DSLKIT.sln
dotnet test DSLKIT.sln
```

- [Project intent and design boundaries](.idd/intent/INDEX.md)
- [Documentation index](docs/README.md)
- [Historical LALR(1) tutorial](docs/lalr1-tutorial.md) by Stephen Jackson
- [Core library](DSLKIT/), [tests](DSLKIT.Test/), [visualizers](DSLKIT.Visualizers/), [browser app](DSLKIT.Visualizer.App/)

DslKit is licensed under the [GNU GPL v3](LICENSE).
