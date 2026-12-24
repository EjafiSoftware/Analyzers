using Microsoft.CodeAnalysis;

namespace Ejafi.Analyzers;

internal static class TypeSymbolExtensions
{
    extension(ITypeSymbol type)
    {
        public bool IsNamed(string containingNamespace, string name) =>
            type.Name == name && type.ContainingNamespace.ToDisplayString() == containingNamespace;
    }
}
