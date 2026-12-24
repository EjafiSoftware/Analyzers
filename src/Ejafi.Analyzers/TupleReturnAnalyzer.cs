using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class TupleReturnAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "EJ1002";

    private const string TaskNamespace = "System.Threading.Tasks";

    private static readonly DiagnosticDescriptor _rule = Rule.Create(
        Id,
        "Return a named record, not a tuple",
        "'{0}' returns a tuple, so return a named record instead");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSignatureAction(AnalyzeSignature);
    }

    private static void AnalyzeSignature(IMethodSymbol method, Action<Diagnostic> report)
    {
        if (method.IsNamedFunction && UnwrapResult(method.ReturnType).IsTupleType && !method.HasInheritedSignature)
        {
            report(Diagnostic.Create(_rule, method.Locations[0], method.Name));
        }
    }

    private static ITypeSymbol UnwrapResult(ITypeSymbol type) =>
        type is INamedTypeSymbol { TypeArguments.Length: 1 } wrapper && IsTransparent(wrapper)
            ? UnwrapResult(wrapper.TypeArguments[0])
            : type;

    private static bool IsTransparent(INamedTypeSymbol wrapper) =>
        wrapper.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
        || wrapper.IsNamed(TaskNamespace, "Task")
        || wrapper.IsNamed(TaskNamespace, "ValueTask");
}
