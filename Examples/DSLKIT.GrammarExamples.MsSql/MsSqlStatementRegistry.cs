using System.Collections.Generic;
using System.Linq;

namespace DSLKIT.GrammarExamples.MsSql
{
    internal sealed class MsSqlStatementRegistry
    {
        private readonly List<StatementSpec> _statements = [];

        public void Add(
            SqlRule symbol,
            SqlRule? implicitSymbol = null,
            bool allowedInFunctionPrelude = true)
        {

            _statements.Add(new StatementSpec(
                symbol,
                implicitSymbol ?? symbol,
                allowedInFunctionPrelude));
        }

        public void AddRange(params SqlRule[] symbols)
        {
            foreach (var symbol in symbols)
                Add(symbol);
        }

        public object[] CreateTopLevelAlternatives()
        {
            return [.. _statements.Select(static statement => (object)statement.Symbol)];
        }

        public object[] CreateImplicitAlternatives()
        {
            return [.. _statements.Select(static statement => (object)statement.ImplicitSymbol)];
        }

        public object[] CreateFunctionPreludeAlternatives()
        {
            return [.. _statements
                .Where(static statement => statement.AllowedInFunctionPrelude)
                .Select(static statement => (object)statement.Symbol)];
        }

        public object[] CreateFunctionImplicitPreludeAlternatives()
        {
            return [.. _statements
                .Where(static statement => statement.AllowedInFunctionPrelude)
                .Select(static statement => (object)statement.ImplicitSymbol)];
        }

        private sealed record StatementSpec(
            SqlRule Symbol,
            SqlRule ImplicitSymbol,
            bool AllowedInFunctionPrelude);
    }
}
