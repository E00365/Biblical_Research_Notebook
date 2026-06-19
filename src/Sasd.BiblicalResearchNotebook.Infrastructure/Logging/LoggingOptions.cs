using Sasd.BiblicalResearchNotebook.Application.Logging;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

/// <summary>
/// Configures local application logging.
/// </summary>
/// <remarks>
/// Defaults are intentionally developer-friendly: logging is enabled and
/// written to the console. File logging is opt-in so that no additional
/// local files are created unexpectedly except for the configuration file.
/// </remarks>
public sealed class LoggingOptions
{
    /// <summary>Gets or sets whether logging is enabled at all.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets the minimum level that should be written.</summary>
    public ApplicationLogLevel MinimumLevel { get; set; } = ApplicationLogLevel.Information;

    /// <summary>Gets or sets whether log entries are written to the console.</summary>
    public bool EnableConsole { get; set; } = true;

    /// <summary>Gets or sets whether log entries are written to a local log file.</summary>
    public bool EnableFile { get; set; }

    /// <summary>
    /// Gets or sets an optional explicit log file path.
    /// If empty and file logging is enabled, the default AppData log file is used.
    /// </summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Gets or sets whether exception messages are included.
    /// </summary>
    /// <remarks>
    /// The default is false to reduce the risk of logging personal notes,
    /// file paths or other sensitive details. Exception type names are still logged.
    /// </remarks>
    public bool IncludeExceptionDetails { get; set; }
}
