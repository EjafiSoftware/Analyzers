namespace Ejafi.Samples;

public static class CancellationTokenName
{
    public static Task WaitAsync(CancellationToken ct) => Task.Delay(1, ct);
}
