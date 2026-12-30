using System;
using System.Linq;
using DSLKIT.Ast;
using DSLKIT.Lexer;
using DSLKIT.Parser;
using DSLKIT.Terminals;
using Xunit;
using static DSLKIT.Terminals.GrammarPatterns;

namespace DSLKIT.Test.ParserTests;

public sealed class GrammarBuilderTypedAstListTests
{
    [Theory]
    [InlineData(false, 0, "", 0)]
    [InlineData(false, 0, "xxx", 3)]
    [InlineData(false, 1, "x", 1)]
    [InlineData(false, 1, "xxx", 3)]
    [InlineData(true, 0, "", 0)]
    [InlineData(true, 0, "x", 1)]
    [InlineData(true, 0, "x,;x,;x", 3)]
    [InlineData(true, 1, "x,;x,;x", 3)]
    public void Repeat_BindsFlatTypedItemsWithoutSeparators(bool delimited, int minimum, string source, int count)
    {
        var builder = new GrammarBuilder().WithStrictConflicts();
        var list = builder.Rule("List");
        var pattern = delimited
            ? SeparatedBy(Seq(",", ";"), "x", minimum)
            : minimum == 0 ? Many("x") : OneOrMore("x");
        list.Repeat<AstTokenNode>(pattern);

        var ast = Assert.IsType<AstListNode<AstTokenNode>>(ParseAst(builder.BuildGrammar(list), source));
        Assert.Equal(count, ast.Items.Count);
        Assert.Equal(count, ast.Children.Count);
        Assert.All(ast.Items, item => Assert.Equal("x", item.Text));
    }

    [Fact]
    public void Repeat_SupportsNestedTypedItemLists()
    {
        var builder = new GrammarBuilder().WithStrictConflicts();
        var outer = builder.Rule("Outer");
        var inner = builder.Rule("Inner");
        var item = builder.Rule("Item");
        inner.Repeat<AstTokenNode>(SeparatedBy(",", "x"));
        item.CanBe(Parens(inner)).As(context => context.AstChild<AstListNode<AstTokenNode>>(1));
        outer.Repeat<AstListNode<AstTokenNode>>(SeparatedBy(";", item));

        var ast = Assert.IsType<AstListNode<AstListNode<AstTokenNode>>>(ParseAst(builder.BuildGrammar(outer), "(x,x);(x)"));
        Assert.Equal(new[] { 2, 1 }, ast.Items.Select(itemList => itemList.Items.Count));
    }

    [Fact]
    public void Repeat_RejectsMultiSymbolItem()
    {
        var builder = new GrammarBuilder();
        Assert.Throws<ArgumentException>(() => builder.Rule("List").Repeat<AstTokenNode>(Many("x", "y")));
    }

    private static IAstNode ParseAst(IGrammar grammar, string source)
    {
        var settings = new LexerSettings();
        foreach (var terminal in grammar.Terminals)
            settings.Add(terminal);
        var tokens = new Lexer.Lexer(settings).GetTokens(new StringSourceStream(source));
        var parsed = new SyntaxParser(grammar).Parse(tokens);
        Assert.True(parsed.IsSuccess, parsed.Error?.Message);
        return new AstBuilder(grammar.AstBindings).Build(parsed.ParseTree!, source);
    }
}
