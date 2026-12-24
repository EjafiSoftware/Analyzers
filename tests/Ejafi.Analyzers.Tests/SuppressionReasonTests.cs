namespace Ejafi.Analyzers.Tests;

public sealed class SuppressionReasonTests
{
    [Theory]
    [InlineData("{|EJ1006:#pragma warning disable CS0168|}")]
    [InlineData("{|EJ1006:#pragma warning disable|}")]
    [InlineData("{|EJ1006:#pragma warning disable CS0168 //|}")]
    [InlineData("""[{|EJ1006:SuppressMessage("Style", "IDE0060")|}]""")]
    [InlineData("""[{|EJ1006:SuppressMessage("Style", "IDE0060", Justification = "")|}]""")]
    [InlineData("""[{|EJ1006:SuppressMessage("Style", "IDE0060", Justification = "<Pending>")|}]""")]
    [InlineData("""[{|EJ1006:UnconditionalSuppressMessage("Style", "IDE0060")|}]""")]
    public async Task Analyze_ReportsSuppression_WhenReasonIsMissing(string suppression) =>
        await RuleVerifier<SuppressionReasonAnalyzer>.VerifyAsync(PlaceBeforeClass(suppression));

    [Theory]
    [InlineData("#pragma warning disable CS0168 // The generator emits this local.")]
    [InlineData("""[SuppressMessage("Style", "IDE0060", Justification = "The framework calls it.")]""")]
    public async Task Analyze_ReportsNothing_WhenReasonIsStated(string suppression) =>
        await RuleVerifier<SuppressionReasonAnalyzer>.VerifyAsync(PlaceBeforeClass(suppression));

    [Theory]
    [InlineData("#pragma warning restore CS0168")]
    [InlineData("[ExcludeFromCodeCoverage]")]
    public async Task Analyze_ReportsNothing_WhenLineIsNotSuppression(string line) =>
        await RuleVerifier<SuppressionReasonAnalyzer>.VerifyAsync(PlaceBeforeClass(line));

    private static string PlaceBeforeClass(string suppression) => $$"""
        using System.Diagnostics.CodeAnalysis;

        {{suppression}}
        public class Subject;
        """;
}
