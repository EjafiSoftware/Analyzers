namespace Ejafi.Samples;

public static class TokenOrder
{
    public static Task WaitAsync(CancellationToken cancellationToken, int delay) => Task.Delay(delay, cancellationToken);
}
