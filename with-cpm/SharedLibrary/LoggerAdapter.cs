using Microsoft.Extensions.Logging;
using SharedLibrary.Abstractions;

namespace SharedLibrary;

/// <summary>
/// Adapter that wraps Microsoft.Extensions.Logging.ILogger.
/// </summary>
public class LoggerAdapter : ILoggerAdapter
{
    private readonly ILogger<LoggerAdapter> _logger;

    public LoggerAdapter(ILogger<LoggerAdapter> logger)
    {
        _logger = logger;
    }

    public void LogInformation(string message)
    {
        _logger.LogInformation(message);
    }

    public void LogWarning(string message)
    {
        _logger.LogWarning(message);
    }

    public void LogError(string message, Exception? exception = null)
    {
        _logger.LogError(exception, message);
    }
}

