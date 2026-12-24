namespace Ejafi.Samples;

public static class NullForgiving
{
    public static int Measure(string? value) => value!.Length;
}
