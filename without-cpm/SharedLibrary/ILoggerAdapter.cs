namespace SharedLibrary.Abstractions;

/// <summary>
/// Abstraction for logging to decouple from specific logging implementations.
/// </summary>
public interface ILoggerAdapter
{
    void LogInformation(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? exception = null);
}

