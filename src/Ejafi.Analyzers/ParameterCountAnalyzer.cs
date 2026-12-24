using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class ParameterCountAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "EJ1003";

    private const int Limit = 3;

    private static readonly DiagnosticDescriptor _rule = Rule.Create(
        Id,
        "Take at most three parameters",
        "'{0}' takes {1} parameters, but the limit is {2}");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSignatureAction(AnalyzeSignature);
    }

    private static void AnalyzeSignature(IMethodSymbol method, Action<Diagnostic> report)
    {
        if (!method.IsNamedFunction || method.HasInheritedSignature || method.IsExtern || method.IsPartialDefinition || method.PartialDefinitionPart is not null)
        {
            return;
        }

        var count = method.Parameters.Count(parameter => !parameter.IsCancellationToken) - (method.IsExtensionMethod ? 1 : 0);
        if (count > Limit)
        {
            report(Diagnostic.Create(_rule, method.Locations[0], method.Name, count, Limit));
        }
    }
}
