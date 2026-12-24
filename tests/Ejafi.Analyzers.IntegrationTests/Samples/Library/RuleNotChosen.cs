namespace Ejafi.Samples;

public sealed class OrderNotFoundException : Exception
{
    public OrderNotFoundException(string message)
        : base(message)
    {
    }
}
