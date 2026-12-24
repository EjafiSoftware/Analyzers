namespace Ejafi.Analyzers.Tests;

public sealed class CancellationTokenNameTests
{
    [Theory]
    [InlineData("public void Run(CancellationToken {|EJ1004:ct|}) { }")]
    [InlineData("public void Run(int count, CancellationToken {|EJ1004:token|} = default) { }")]
    [InlineData("public Subject(CancellationToken {|EJ1004:ct|}) { }")]
    [InlineData("public void Run() { void Nested(CancellationToken {|EJ1004:ct|}) { } Nested(default); }")]
    [InlineData("public class Nested(CancellationToken {|EJ1004:ct|}) { public bool Stopped => ct.IsCancellationRequested; }")]
    public async Task Analyze_ReportsParameter_WhenTokenHasAnotherName(string member) =>
        await RuleVerifier<CancellationTokenNameAnalyzer>.VerifyAsync(WrapInClass(member));

    [Fact]
    public async Task Analyze_ReportsNothing_WhenNameIsCorrect() =>
        await RuleVerifier<CancellationTokenNameAnalyzer>.VerifyAsync(WrapInClass("public void Run(CancellationToken cancellationToken) { }"));

    [Theory]
    [InlineData("public void Run(CancellationToken request, CancellationToken shutdown) { }")]
    [InlineData("public record Job(CancellationToken Stopping);")]
    [InlineData("public Action<CancellationToken> Handler { get; } = ct => { };")]
    public async Task Analyze_ReportsNothing_WhenParameterIsExempt(string member) =>
        await RuleVerifier<CancellationTokenNameAnalyzer>.VerifyAsync(WrapInClass(member));

    [Theory]
    [InlineData("public class Subject : Contract { public override void Run(CancellationToken ct) { } }")]
    [InlineData("public class Subject : IContract { public void Run(CancellationToken ct) { } }")]
    public async Task Analyze_ReportsOnlyContract_WhenSignatureIsInherited(string subject) =>
        await RuleVerifier<CancellationTokenNameAnalyzer>.VerifyAsync($$"""
            using System.Threading;

            public abstract class Contract
            {
                public abstract void Run(CancellationToken {|EJ1004:ct|});
            }

            public interface IContract
            {
                void Run(CancellationToken {|EJ1004:ct|});
            }

            {{subject}}
            """);

    private static string WrapInClass(string member) => $$"""
        using System;
        using System.Threading;

        public class Subject
        {
            {{member}}
        }
        """;
}
