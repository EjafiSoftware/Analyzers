using Microsoft.CodeAnalysis;

namespace Ejafi.Analyzers;

internal static class ParameterSymbolExtensions
{
    extension(IParameterSymbol parameter)
    {
        public bool IsCancellationToken => parameter.Type is
        {
            Name: "CancellationToken",
            ContainingNamespace: { Name: "Threading", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } }
        };
    }
}
