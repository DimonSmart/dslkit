using System;
using System.Collections.Generic;
using System.Linq;

namespace DSLKIT.Parser;

/// <summary>Raised by strict grammar compilation when a parser conflict has no explicit resolution.</summary>
public sealed class GrammarConflictException : InvalidOperationException
{
    internal GrammarConflictException(IReadOnlyList<ParserConflict> conflicts)
        : base($"Grammar has {conflicts.Count} unresolved parser conflict(s): " +
               string.Join("; ", conflicts.Take(3).Select(conflict =>
                   $"{conflict.Kind} in state {conflict.StateNumber}, lookahead '{conflict.TerminalName}': " +
                   $"{conflict.ExistingAction} vs {conflict.IncomingAction}")))
    {
        Conflicts = conflicts.ToList().AsReadOnly();
    }

    public IReadOnlyList<ParserConflict> Conflicts { get; }
}
