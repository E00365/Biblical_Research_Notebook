namespace Sasd.BiblicalResearchNotebook.Application.Logging;

/// <summary>
/// Convenience methods for writing typed log entries.
/// </summary>
public static class ApplicationLoggerExtensions
{
    /// <summary>Writes a debug log entry.</summary>
    public static void LogDebug(this IApplicationLogger logger, string message)
    {
        logger.Log(ApplicationLogLevel.Debug, message);
    }

    /// <summary>Writes an informational log entry.</summary>
    public static void LogInformation(this IApplicationLogger logger, string message)
    {
        logger.Log(ApplicationLogLevel.Information, message);
    }

    /// <summary>Writes a warning log entry.</summary>
    public static void LogWarning(this IApplicationLogger logger, string message)
    {
        logger.Log(ApplicationLogLevel.Warning, message);
    }

    /// <summary>Writes an error log entry.</summary>
    public static void LogError(this IApplicationLogger logger, string message, Exception? exception = null)
    {
        logger.Log(ApplicationLogLevel.Error, message, exception);
    }

    /// <summary>Writes a critical log entry.</summary>
    public static void LogCritical(this IApplicationLogger logger, string message, Exception? exception = null)
    {
        logger.Log(ApplicationLogLevel.Critical, message, exception);
    }
}
