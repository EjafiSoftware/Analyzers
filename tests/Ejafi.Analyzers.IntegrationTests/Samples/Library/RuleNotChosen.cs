namespace Ejafi.Samples;

public sealed class OrderNotFoundException(string message) : Exception(message);
