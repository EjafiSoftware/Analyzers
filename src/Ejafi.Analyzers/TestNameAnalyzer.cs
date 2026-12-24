using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class TestNameAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "EJ1005";

    private const int PartCount = 3;

    private static readonly DiagnosticDescriptor _rule = Rule.Create(
        Id,
        "Give a test name three parts",
        "Rename '{0}' to the form Method_ExpectedBehavior_Condition");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(AnalyzeMethod, SymbolKind.Method);
    }

    private static void AnalyzeMethod(SymbolAnalysisContext context)
    {
        var method = (IMethodSymbol)context.Symbol;
        if (IsTest(method) && !HasThreeParts(method.Name))
        {
            context.ReportDiagnostic(Diagnostic.Create(_rule, method.Locations[0], method.Name));
        }
    }

    private static bool HasThreeParts(string name)
    {
        var parts = name.Split('_');
        return parts.Length == PartCount && parts.All(part => part.Length > 0);
    }

    private static bool IsTest(IMethodSymbol method) =>
        method
            .GetAttributes()
            .Any(attribute => IsFact(attribute.AttributeClass));

    private static bool IsFact(INamedTypeSymbol? attribute) =>
        attribute is not null
        && (attribute is { Name: "FactAttribute", ContainingNamespace: { Name: "Xunit", ContainingNamespace.IsGlobalNamespace: true } }
            || IsFact(attribute.BaseType));
}
