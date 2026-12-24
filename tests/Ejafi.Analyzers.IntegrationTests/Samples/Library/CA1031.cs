namespace Ejafi.Samples;

public static class CatchAll
{
    public static void Run(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.HResult);
        }
    }
}
