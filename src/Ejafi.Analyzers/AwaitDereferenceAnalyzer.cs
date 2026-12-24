using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class AwaitDereferenceAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "EJ1001";

    private static readonly DiagnosticDescriptor _rule = Rule.Create(
        Id,
        "Await on its own line before using the result",
        "Store the awaited result in a local before using it");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(AnalyzeAwait, SyntaxKind.AwaitExpression);
    }

    private static void AnalyzeAwait(SyntaxNodeAnalysisContext context)
    {
        if (IsDereferenced((AwaitExpressionSyntax)context.Node))
        {
            context.ReportDiagnostic(Diagnostic.Create(_rule, context.Node.GetLocation()));
        }
    }

    private static bool IsDereferenced(AwaitExpressionSyntax awaitExpression)
    {
        SyntaxNode result = awaitExpression;
        while (result.Parent is ParenthesizedExpressionSyntax or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression })
        {
            result = result.Parent;
        }

        return result.Parent switch
        {
            MemberAccessExpressionSyntax access => access.Expression == result,
            ElementAccessExpressionSyntax access => access.Expression == result,
            ConditionalAccessExpressionSyntax access => access.Expression == result,
            _ => false
        };
    }
}
