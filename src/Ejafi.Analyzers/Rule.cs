using Microsoft.CodeAnalysis;

namespace Ejafi.Analyzers;

internal static class Rule
{
    private const string Category = "Ejafi";
    private const string Documentation = "https://github.com/EjafiSoftware/Analyzers#";

    public static DiagnosticDescriptor Create(string id, string title, string message) => new(
        id,
        title,
        message,
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: Documentation + id.ToLowerInvariant());
}
