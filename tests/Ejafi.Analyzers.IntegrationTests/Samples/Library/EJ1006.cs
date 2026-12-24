namespace Ejafi.Samples;

public static class SuppressionReason
{
    #pragma warning disable CS0168
    public static int Run(int value) => value;
#pragma warning restore CS0168
}
