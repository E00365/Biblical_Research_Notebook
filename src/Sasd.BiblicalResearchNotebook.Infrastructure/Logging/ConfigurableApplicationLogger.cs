using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

/// <summary>
/// Application logger that can write to the console and optionally to a local file.
/// </summary>
public sealed class ConfigurableApplicationLogger : IApplicationLogger
{
    private readonly LoggingOptions _options;
    private readonly string _defaultLogFilePath;
    private readonly object _syncRoot = new();

    /// <summary>Creates a configurable logger.</summary>
    public ConfigurableApplicationLogger(LoggingOptions options, AppDataPathProvider pathProvider)
    {
        _options = options;
        _defaultLogFilePath = pathProvider.GetDefaultLogFilePath();
    }

    /// <inheritdoc />
    public void Log(ApplicationLogLevel level, string message, Exception? exception = null)
    {
        if (!ShouldLog(level))
        {
            return;
        }

        var line = FormatLine(level, message, exception);

        lock (_syncRoot)
        {
            if (_options.EnableConsole)
            {
                Console.WriteLine(line);
            }

            if (_options.EnableFile)
            {
                WriteToFile(line);
            }
        }
    }

    private bool ShouldLog(ApplicationLogLevel level)
    {
        if (!_options.Enabled || _options.MinimumLevel == ApplicationLogLevel.None)
        {
            return false;
        }

        return level >= _options.MinimumLevel;
    }

    private string FormatLine(ApplicationLogLevel level, string message, Exception? exception)
    {
        var timestamp = DateTimeOffset.Now.ToString("O");
        var safeMessage = string.IsNullOrWhiteSpace(message) ? "(no message)" : message.Trim();
        var line = $"{timestamp} [{level}] {safeMessage}";

        if (exception is null)
        {
            return line;
        }

        var exceptionText = _options.IncludeExceptionDetails
            ? $" Exception={exception.GetType().Name}: {exception.Message}"
            : $" Exception={exception.GetType().Name}";

        return line + exceptionText;
    }

    private void WriteToFile(string line)
    {
        var filePath = string.IsNullOrWhiteSpace(_options.FilePath)
            ? _defaultLogFilePath
            : _options.FilePath!;

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.AppendAllText(filePath, line + Environment.NewLine);
    }
}
