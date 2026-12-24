namespace Ejafi.Samples;

public static class ConcreteReturn
{
    public static long Measure()
    {
        using var stream = Open();
        return stream.Length;
    }

    private static Stream Open() => new MemoryStream();
}
