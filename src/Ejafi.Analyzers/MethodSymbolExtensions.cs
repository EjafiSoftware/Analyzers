using Microsoft.CodeAnalysis;

namespace Ejafi.Analyzers;

internal static class MethodSymbolExtensions
{
    extension(IMethodSymbol method)
    {
        public bool IsNamedFunction => method.MethodKind is MethodKind.Ordinary or MethodKind.LocalFunction;

        public bool IsRecordConstructor => method is { MethodKind: MethodKind.Constructor, ContainingType.IsRecord: true };

        public bool HasInheritedSignature =>
            method.IsOverride || !method.ExplicitInterfaceImplementations.IsEmpty || method.ImplementsInterfaceImplicitly;

        private bool ImplementsInterfaceImplicitly =>
            method.ContainingType.AllInterfaces
                .SelectMany(contract => contract.GetMembers(method.Name))
                .Any(member => SymbolEqualityComparer.Default.Equals(method.ContainingType.FindImplementationForInterfaceMember(member), method));
    }
}
