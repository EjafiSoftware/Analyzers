namespace Ejafi.Analyzers.Tests;

public sealed class TestNameTests
{
    [Theory]
    [InlineData("[Fact] public void {|EJ1005:Ship|}() { }")]
    [InlineData("[Fact] public void {|EJ1005:Ship_FailsWhenShipped|}() { }")]
    [InlineData("[Theory] public void {|EJ1005:Ship_Order_Fails_WhenShipped|}() { }")]
    [InlineData("[Fact] public void {|EJ1005:Ship__WhenShipped|}() { }")]
    [InlineData("[CustomFact] public void {|EJ1005:Ship|}() { }")]
    public async Task Analyze_ReportsTest_WhenNameLacksThreeParts(string member) =>
        await RuleVerifier<TestNameAnalyzer>.VerifyAsync(WrapInClass(member));

    [Fact]
    public async Task Analyze_ReportsNothing_WhenNameHasThreeParts() =>
        await RuleVerifier<TestNameAnalyzer>.VerifyAsync(WrapInClass("[Fact] public void Ship_Fails_WhenShipped() { }"));

    [Theory]
    [InlineData("public void Ship() { }")]
    [InlineData("[Obsolete] public void Ship() { }")]
    public async Task Analyze_ReportsNothing_WhenMethodIsNotTest(string member) =>
        await RuleVerifier<TestNameAnalyzer>.VerifyAsync(WrapInClass(member));

    private static string WrapInClass(string member) => $$"""
        using System;
        using Xunit;

        namespace Xunit
        {
            public class FactAttribute : Attribute;

            public class TheoryAttribute : FactAttribute;
        }

        public class CustomFactAttribute : FactAttribute;

        public class Subject
        {
            {{member}}
        }
        """;
}
