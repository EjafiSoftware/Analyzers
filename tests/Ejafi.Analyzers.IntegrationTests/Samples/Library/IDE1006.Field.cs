namespace Ejafi.Samples;

public static class FieldName
{
    private static readonly int[] Values = [1, 2];

    public static int Read(int index) => Values[index];
}
