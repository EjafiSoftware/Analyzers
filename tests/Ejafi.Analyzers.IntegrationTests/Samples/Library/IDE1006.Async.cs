namespace Ejafi.Samples;

public static class AsyncSuffix
{
    public static async Task Save(CancellationToken cancellationToken) => await Task.Delay(1, cancellationToken);
}
