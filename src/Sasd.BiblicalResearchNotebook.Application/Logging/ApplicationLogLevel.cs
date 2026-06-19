namespace Sasd.BiblicalResearchNotebook.Application.Logging;

/// <summary>
/// Defines the severity of an application log entry.
/// </summary>
public enum ApplicationLogLevel
{
    /// <summary>Very detailed diagnostic information.</summary>
    Trace = 0,

    /// <summary>Diagnostic information useful during development.</summary>
    Debug = 1,

    /// <summary>Normal operational information.</summary>
    Information = 2,

    /// <summary>A recoverable or noteworthy situation.</summary>
    Warning = 3,

    /// <summary>An operation failed, but the application may continue running.</summary>
    Error = 4,

    /// <summary>A serious failure that may prevent continued operation.</summary>
    Critical = 5,

    /// <summary>Disables logging.</summary>
    None = 6
}
