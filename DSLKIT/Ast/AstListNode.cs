using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using DSLKIT.Terminals;

namespace DSLKIT.Ast
{
    public class AstListNode : AstNodeBase
    {
        public AstListNode(AstBuildContext context, IReadOnlyList<IAstNode> children)
            : base(context, children)
        {
        }

        public IReadOnlyList<IAstNode> Items => Children;
    }

    /// <summary>A flat, typed view of a repeated grammar item. Separators are not AST items.</summary>
    public sealed class AstListNode<TItem> : AstNodeBase where TItem : class, IAstNode
    {
        private readonly ImmutableList<TItem> _items;

        private AstListNode(AstBuildContext context, ImmutableList<TItem> items) : base(context, items)
        {
            _items = items;
        }

        public IReadOnlyList<TItem> Items => _items;
        public override string DisplayName => Context.ParseNode.Term.Name;

        internal static AstListNode<TItem> FromRepetition(AstBuildContext context, RepetitionProductionKind kind)
        {
            var items = kind switch
            {
                RepetitionProductionKind.Empty => ImmutableList<TItem>.Empty,
                RepetitionProductionKind.Single => ImmutableList.Create(context.AstChild<TItem>(0)),
                RepetitionProductionKind.Append => context.AstChild<AstListNode<TItem>>(0)._items
                    .Add(context.AstChild<TItem>(context.AstChildren.Count - 1)),
                RepetitionProductionKind.Forward => context.AstChild<AstListNode<TItem>>(0)._items,
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };
            return new AstListNode<TItem>(context, items);
        }
    }
}
