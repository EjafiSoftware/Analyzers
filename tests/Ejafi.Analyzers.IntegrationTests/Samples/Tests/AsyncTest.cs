using Xunit;

namespace Ejafi.Samples;

public sealed class AsyncTest
{
    [Fact]
    public async Task Ship_Succeeds_ByDefault() => await Task.Yield();
}
