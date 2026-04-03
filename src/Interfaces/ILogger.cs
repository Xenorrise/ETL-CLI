namespace ETL_CLI.Interfaces;

public interface ILogger
{
    void LogError(Exception ex, string message);
}

public class ConsoleLogger : ILogger
{
    public void LogError(Exception ex, string message)
    {
        Console.WriteLine($"[ERROR] {message}: {ex.Message}");
    }
}