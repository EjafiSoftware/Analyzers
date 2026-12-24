using Ejafi.Analyzers.CodeFixes;

namespace Ejafi.Analyzers.Tests;

public sealed class AwaitDereferenceCodeFixTests
{
    [Theory]
    [InlineData("return ({|EJ1001:await source|}).Length;", "var result = await source;\n        return result.Length;")]
    [InlineData("var length = ({|EJ1001:await source|}).Length;\n        return length;", "var result = await source;\n        var length = result.Length;\n        return length;")]
    [InlineData("Accept(5, ({|EJ1001:await source|}).Length);\n        return 0;", "var result = await source;\n        Accept(5, result.Length);\n        return 0;")]
    [InlineData("return ({|EJ1001:await source|})?.Length ?? 0;", "var result = await source;\n        return result?.Length ?? 0;")]
    [InlineData("return (({|EJ1001:await source|})).Length;", "var result = await source;\n        return result.Length;")]
    public async Task Fix_MovesAwaitToItsOwnLine_WhenItRunsFirst(string statement, string expected) =>
        await VerifyAsync(statement, expected);

    [Fact]
    public async Task Fix_PicksUnusedName_WhenResultIsTaken() =>
        await VerifyAsync(
            "var result = 1;\n        return ({|EJ1001:await source|}).Length + result;",
            "var result = 1;\n        var result2 = await source;\n        return result2.Length + result;");

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public async Task Fix_KeepsLineEnding_WhenDocumentUsesIt(string lineEnding) =>
        await CodeFixVerifier<AwaitDereferenceAnalyzer, AwaitDereferenceCodeFix>.VerifyAsync(
            WrapInMethod("return ({|EJ1001:await source|}).Length;").ReplaceLineEndings(lineEnding),
            WrapInMethod("var result = await source;\n        return result.Length;").ReplaceLineEndings(lineEnding));

    [Theory]
    [InlineData("return ready ? ({|EJ1001:await source|}).Length : 0;")]
    [InlineData("return ready && ({|EJ1001:await source|}).Length > 1 ? 1 : 0;")]
    [InlineData("return Accept(Accept(1, 2), ({|EJ1001:await source|}).Length);")]
    [InlineData("while (({|EJ1001:await source|}).Length > 1) { }\n        return 0;")]
    [InlineData("if (ready) return ({|EJ1001:await source|}).Length;\n        return 0;")]
    [InlineData("System.Func<Task<int>> read = async () => ({|EJ1001:await source|}).Length;\n        return await read();")]
    [InlineData("int first = 1, second = ({|EJ1001:await source|}).Length;\n        return first + second;")]
    public async Task Fix_IsNotOffered_WhenMovingAwaitCouldChangeBehavior(string statement) =>
        await VerifyAsync(statement, statement);

    private static async Task VerifyAsync(string statement, string expected) =>
        await CodeFixVerifier<AwaitDereferenceAnalyzer, AwaitDereferenceCodeFix>.VerifyAsync(
            WrapInMethod(statement).ReplaceLineEndings("\n"),
            WrapInMethod(expected).ReplaceLineEndings("\n"));

    private static string WrapInMethod(string statement) => $$"""
        using System.Threading.Tasks;

        public static class Subject
        {
            public static async Task<int> ReadAsync(Task<string> source, bool ready)
            {
                {{statement}}
            }

            private static int Accept(int first, int second) => first + second;
        }
        """;
}
