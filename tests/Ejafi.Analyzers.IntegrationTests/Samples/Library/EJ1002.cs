namespace Ejafi.Samples;

public static class TupleReturn
{
    public static (int Low, int High) Find(int value) => (value, value + 1);
}
