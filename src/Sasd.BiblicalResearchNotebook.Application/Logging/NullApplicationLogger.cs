namespace Sasd.BiblicalResearchNotebook.Application.Logging;

/// <summary>
/// Logger implementation that intentionally discards all log messages.
/// </summary>
public sealed class NullApplicationLogger : IApplicationLogger
{
    /// <summary>Gets the shared no-op logger instance.</summary>
    public static NullApplicationLogger Instance { get; } = new();

    private NullApplicationLogger()
    {
    }

    /// <inheritdoc />
    public void Log(ApplicationLogLevel level, string message, Exception? exception = null)
    {
        // Intentionally empty. Useful for tests and optional dependencies.
    }
}
