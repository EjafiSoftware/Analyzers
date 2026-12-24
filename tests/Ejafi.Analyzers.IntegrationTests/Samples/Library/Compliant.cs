namespace Ejafi.Samples;

public sealed class Compliant(TimeProvider clock, IReadOnlyList<int> amounts, string name, int limit) : Exception
{
    private static readonly int[] _defaults = [1, 2];

    public static Compliant Create() => new(TimeProvider.System, _defaults, string.Empty, 3);

    public string Name { get; } = name;

    public async Task<int> SumAsync(Task<int> pending, CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(limit), clock, cancellationToken);
        var extra = await pending;
        return amounts.Sum() + extra;
    }
}
