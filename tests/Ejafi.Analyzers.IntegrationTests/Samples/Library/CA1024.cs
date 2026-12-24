namespace Ejafi.Samples;

public static class NoArgumentGetter
{
    private static readonly int[] _values = [1, 2];

    public static int GetTotal() => _values.Length;
}
