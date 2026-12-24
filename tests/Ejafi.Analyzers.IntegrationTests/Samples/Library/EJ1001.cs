namespace Ejafi.Samples;

public static class AwaitDereference
{
    public static async Task<int> MeasureAsync(Task<string> source) => (await source).Length;
}
