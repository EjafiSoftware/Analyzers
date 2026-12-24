namespace Ejafi.Analyzers.Tests;

public sealed class TupleReturnTests
{
    [Theory]
    [InlineData("public (int Low, int High) {|EJ1002:Read|}() => (1, 2);")]
    [InlineData("private static (int, int) {|EJ1002:Read|}() => (1, 2);")]
    [InlineData("public (int, int)? {|EJ1002:Read|}() => null;")]
    [InlineData("public Task<(int, int)> {|EJ1002:ReadAsync|}() => Task.FromResult((1, 2));")]
    [InlineData("public ValueTask<(int, int)?> {|EJ1002:ReadAsync|}() => default;")]
    [InlineData("public void Run() { (int, int) {|EJ1002:Read|}() => (1, 2); Read(); }")]
    public async Task Analyze_ReportsMethod_WhenItReturnsTuple(string member) =>
        await RuleVerifier<TupleReturnAnalyzer>.VerifyAsync(WrapInClass(member));

    [Theory]
    [InlineData("public class Subject : Contract { public override (int, int) Read() => (1, 2); }")]
    [InlineData("public class Subject : IContract { public (int, int) Read() => (1, 2); }")]
    [InlineData("public class Subject : IContract { (int, int) IContract.Read() => (1, 2); }")]
    public async Task Analyze_ReportsOnlyContract_WhenSignatureIsInherited(string subject) =>
        await RuleVerifier<TupleReturnAnalyzer>.VerifyAsync($$"""
            public abstract class Contract
            {
                public abstract (int, int) {|EJ1002:Read|}();
            }

            public interface IContract
            {
                (int, int) {|EJ1002:Read|}();
            }

            {{subject}}
            """);

    [Fact]
    public async Task Analyze_ReportsNothing_WhenPropertyHoldsTuple() =>
        await RuleVerifier<TupleReturnAnalyzer>.VerifyAsync(WrapInClass("public (int, int) Range { get; } = (1, 2);"));

    [Fact]
    public async Task Analyze_ReportsNothing_WhenWrapperOnlySharesTaskName() =>
        await RuleVerifier<TupleReturnAnalyzer>.VerifyAsync("""
            public class Task<T>;

            public class Subject
            {
                public Task<(int, int)> Read() => new();
            }
            """);

    private static string WrapInClass(string member) => $$"""
        using System.Threading.Tasks;

        public class Subject
        {
            {{member}}
        }
        """;
}
