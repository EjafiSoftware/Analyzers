using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

namespace Ejafi.Analyzers.Tests;

internal static class RuleVerifier<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    public static async Task VerifyAsync(string markedSource)
    {
        var test = new CSharpAnalyzerTest<TAnalyzer, DefaultVerifier>
        {
            TestCode = markedSource,
            ReferenceAssemblies = ReferenceAssemblies.Net.Net100,
            TestBehaviors = TestBehaviors.SkipSuppressionCheck
        };

        await test.RunAsync(TestContext.Current.CancellationToken);
    }
}
