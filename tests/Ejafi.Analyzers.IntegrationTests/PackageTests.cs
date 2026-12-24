namespace Ejafi.Analyzers.IntegrationTests;

public sealed class PackageTests(PackedPackage package) : IClassFixture<PackedPackage>
{
    [Theory]
    [InlineData("EJ1001", "EJ1001.cs")]
    [InlineData("EJ1002", "EJ1002.cs")]
    [InlineData("EJ1003", "EJ1003.cs")]
    [InlineData("EJ1004", "EJ1004.cs")]
    [InlineData("EJ1006", "EJ1006.cs")]
    [InlineData("IDE0011", "IDE0011.cs")]
    [InlineData("IDE0060", "IDE0060.cs")]
    [InlineData("IDE0072", "IDE0072.cs")]
    [InlineData("IDE0130", "IDE0130.cs")]
    [InlineData("IDE1006", "IDE1006.Async.cs")]
    [InlineData("IDE1006", "IDE1006.Field.cs")]
    [InlineData("IDE1006", "IDE1006.Interface.cs")]
    [InlineData("CA1024", "CA1024.cs")]
    [InlineData("CA1031", "CA1031.cs")]
    [InlineData("CA1068", "CA1068.cs")]
    [InlineData("CA1859", "CA1859.cs")]
    [InlineData("RCS1056", "RCS1056.cs")]
    [InlineData("RCS1060", "RCS1060.cs")]
    [InlineData("RCS1078", "RCS1078.cs")]
    [InlineData("RCS1246", "RCS1246.cs")]
    [InlineData("RCS1248", "RCS1248.cs")]
    [InlineData("NX0001", "NX0001.cs")]
    [InlineData("RS0030", "RS0030.cs")]
    public void Build_ReportsOnlyThatRule_WhenLibraryBreaksIt(string rule, string file) =>
        package.Library.ListRules(file).Should().Equal(rule);

    [Fact]
    public void Build_ReportsRule_WhenTestNameLacksParts() =>
        package.Tests.ListRules("EJ1005.cs").Should().Equal("EJ1005");

    [Fact]
    public void Build_ReportsNothing_WhenCodeFollowsStandards() =>
        package.Library.ListRules("Compliant.cs").Should().BeEmpty();

    [Fact]
    public void Build_ReportsNothing_WhenDependencyRuleIsNotChosen() =>
        package.Library.ListRules("RuleNotChosen.cs").Should().BeEmpty();

    [Fact]
    public void Build_ReportsNothing_WhenEditorConfigTurnsRuleOff() =>
        package.Library.ListRules("Overridden.cs").Should().BeEmpty();

    [Fact]
    public void Build_ReportsNothing_WhenAsyncTestLacksSuffix() =>
        package.Tests.ListRules("AsyncTest.cs").Should().BeEmpty();
}
