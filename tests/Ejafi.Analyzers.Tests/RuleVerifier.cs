using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

namespace Ejafi.Analyzers.Tests;

internal static class RuleVerifier<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    public static async Task VerifyAsync(string markedSource) =>
        await CodeFixVerifier<TAnalyzer, EmptyCodeFixProvider>.VerifyAsync(markedSource, markedSource);
}
