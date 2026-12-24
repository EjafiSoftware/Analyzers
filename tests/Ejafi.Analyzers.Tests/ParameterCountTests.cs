namespace Ejafi.Analyzers.Tests;

public sealed class ParameterCountTests
{
    [Theory]
    [InlineData("public void {|EJ1003:Run|}(int a, int b, int c, int d) { }")]
    [InlineData("public void {|EJ1003:Run|}(int a, int b, int c, int d, CancellationToken cancellationToken) { }")]
    [InlineData("public void Run() { void {|EJ1003:Nested|}(int a, int b, int c, int d) { } Nested(1, 2, 3, 4); }")]
    public async Task Analyze_ReportsMethod_WhenItTakesMoreThanThreeParameters(string member) =>
        await RuleVerifier<ParameterCountAnalyzer>.VerifyAsync(WrapInClass(member));

    [Theory]
    [InlineData("public void Run(int a, int b, int c) { }")]
    [InlineData("public void Run(int a, int b, int c, CancellationToken cancellationToken) { }")]
    [InlineData("public Subject(int a, int b, int c, int d) { }")]
    [InlineData("public record Order(int A, int B, int C, int D);")]
    [InlineData("[DllImport(\"native\")] public static extern void Run(int a, int b, int c, int d);")]
    [InlineData("static partial void Run(int a, int b, int c, int d);")]
    public async Task Analyze_ReportsNothing_WhenParametersAreExempt(string member) =>
        await RuleVerifier<ParameterCountAnalyzer>.VerifyAsync(WrapInClass(member));

    [Fact]
    public async Task Analyze_ReportsNothing_WhenFourthParameterIsReceiver() =>
        await RuleVerifier<ParameterCountAnalyzer>.VerifyAsync("""
            public static class Subject
            {
                public static void Run(this string receiver, int a, int b, int c) { }
            }
            """);

    [Theory]
    [InlineData("public class Subject : Contract { public override void Run(int a, int b, int c, int d) { } }")]
    [InlineData("public class Subject : IContract { public void Run(int a, int b, int c, int d) { } }")]
    public async Task Analyze_ReportsOnlyContract_WhenSignatureIsInherited(string subject) =>
        await RuleVerifier<ParameterCountAnalyzer>.VerifyAsync($$"""
            public abstract class Contract
            {
                public abstract void {|EJ1003:Run|}(int a, int b, int c, int d);
            }

            public interface IContract
            {
                void {|EJ1003:Run|}(int a, int b, int c, int d);
            }

            {{subject}}
            """);

    private static string WrapInClass(string member) => $$"""
        using System.Runtime.InteropServices;
        using System.Threading;

        public partial class Subject
        {
            {{member}}
        }
        """;
}
