namespace Ejafi.Analyzers.Tests;

public sealed class AwaitDereferenceTests
{
    [Theory]
    [InlineData("return ({|EJ1001:await source|}).Length;")]
    [InlineData("return ({|EJ1001:await source|})[0];")]
    [InlineData("return ({|EJ1001:await source|})?.Length ?? 0;")]
    [InlineData("return (({|EJ1001:await source|})).Length;")]
    [InlineData("return ({|EJ1001:await source|})!.Length;")]
    public async Task Analyze_ReportsAwait_WhenResultIsDereferencedInPlace(string statement) =>
        await RuleVerifier<AwaitDereferenceAnalyzer>.VerifyAsync(WrapInMethod(statement));

    [Theory]
    [InlineData("var text = await source; return text.Length;")]
    [InlineData("var text = (await source); return text.Length;")]
    [InlineData("return int.Parse(await source);")]
    public async Task Analyze_ReportsNothing_WhenResultIsNotDereferenced(string statement) =>
        await RuleVerifier<AwaitDereferenceAnalyzer>.VerifyAsync(WrapInMethod(statement));

    private static string WrapInMethod(string statement) => $$"""
        #nullable enable
        using System.Threading.Tasks;

        public static class Subject
        {
            public static async Task<int> ReadAsync(Task<string> source)
            {
                {{statement}}
            }
        }
        """;
}
