using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Ejafi.Analyzers;

internal static class SignatureAnalysis
{
    public static void RegisterSignatureAction(this AnalysisContext context, Action<IMethodSymbol, Action<Diagnostic>> analyze)
    {
        context.RegisterSymbolAction(
            symbolContext => analyze((IMethodSymbol)symbolContext.Symbol, symbolContext.ReportDiagnostic),
            SymbolKind.Method);
        context.RegisterSyntaxNodeAction(
            nodeContext => AnalyzeLocalFunction(nodeContext, analyze),
            SyntaxKind.LocalFunctionStatement);
    }

    private static void AnalyzeLocalFunction(SyntaxNodeAnalysisContext context, Action<IMethodSymbol, Action<Diagnostic>> analyze)
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, context.CancellationToken) is IMethodSymbol localFunction)
        {
            analyze(localFunction, context.ReportDiagnostic);
        }
    }
}
