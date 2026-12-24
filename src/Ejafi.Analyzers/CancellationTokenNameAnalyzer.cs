using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class CancellationTokenNameAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "EJ1004";
    public const string ExpectedName = "cancellationToken";

    private static readonly DiagnosticDescriptor _rule = Rule.Create(
        Id,
        $"Call the cancellation token {ExpectedName}",
        $"Rename '{{0}}' to '{ExpectedName}'");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSignatureAction(AnalyzeSignature);
    }

    private static void AnalyzeSignature(IMethodSymbol method, Action<Diagnostic> report)
    {
        if (method.IsImplicitlyDeclared || method.HasInheritedSignature || method.IsRecordConstructor)
        {
            return;
        }

        var tokens = method.Parameters
            .Where(parameter => parameter.IsCancellationToken)
            .ToArray();
        if (tokens.Length == 1 && tokens[0].Name != ExpectedName)
        {
            report(Diagnostic.Create(_rule, tokens[0].Locations[0], tokens[0].Name));
        }
    }
}
