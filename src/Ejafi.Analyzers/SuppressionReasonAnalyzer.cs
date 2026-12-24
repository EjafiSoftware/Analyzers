using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class SuppressionReasonAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "EJ1006";

    private const string AttributeNamespace = "System.Diagnostics.CodeAnalysis";
    private const string Placeholder = "<Pending>";

    private static readonly DiagnosticDescriptor _rule = Rule.Create(
        Id,
        "State the reason for a suppression",
        "State why this warning is suppressed");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxTreeAction(AnalyzePragmas);
        context.RegisterSyntaxNodeAction(AnalyzeAttribute, SyntaxKind.Attribute);
    }

    private static void AnalyzePragmas(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        if (!root.ContainsDirectives)
        {
            return;
        }

        var unexplained = root
            .DescendantTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<PragmaWarningDirectiveTriviaSyntax>()
            .Where(pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword) && !HasReason(pragma));
        foreach (var pragma in unexplained)
        {
            context.ReportDiagnostic(Diagnostic.Create(_rule, pragma.GetLocation()));
        }
    }

    private static bool HasReason(PragmaWarningDirectiveTriviaSyntax pragma) =>
        pragma
            .DescendantTrivia()
            .Any(trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) && trivia.ToString().Trim('/', ' ').Length > 0);

    private static void AnalyzeAttribute(SyntaxNodeAnalysisContext context)
    {
        var attribute = (AttributeSyntax)context.Node;
        if (IsSuppression(context.SemanticModel.GetTypeInfo(attribute, context.CancellationToken).Type) && !HasJustification(attribute, context))
        {
            context.ReportDiagnostic(Diagnostic.Create(_rule, attribute.GetLocation()));
        }
    }

    private static bool IsSuppression(ITypeSymbol? type) =>
        type is not null
        && (type.IsNamed(AttributeNamespace, "SuppressMessageAttribute") || type.IsNamed(AttributeNamespace, "UnconditionalSuppressMessageAttribute"));

    private static bool HasJustification(AttributeSyntax attribute, SyntaxNodeAnalysisContext context)
    {
        var justification = attribute.ArgumentList?.Arguments.FirstOrDefault(argument => argument.NameEquals?.Name.Identifier.Text == nameof(SuppressMessageAttribute.Justification));
        return justification is not null
            && context.SemanticModel.GetConstantValue(justification.Expression, context.CancellationToken).Value is string reason
            && !string.IsNullOrWhiteSpace(reason)
            && reason != Placeholder;
    }
}
