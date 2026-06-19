namespace Sasd.BiblicalResearchNotebook.Application.Logging;

/// <summary>
/// Minimal logging abstraction used by the application layer.
/// </summary>
/// <remarks>
/// The domain layer intentionally does not depend on this interface.
/// Logging is an application/infrastructure concern and must not become
/// a source of business rules or hidden side effects.
/// </remarks>
public interface IApplicationLogger
{
    /// <summary>
    /// Writes one log entry.
    /// </summary>
    /// <param name="level">Severity level of the entry.</param>
    /// <param name="message">Short operational message. Do not include private study content.</param>
    /// <param name="exception">Optional exception. Implementations should avoid logging sensitive details by default.</param>
    void Log(ApplicationLogLevel level, string message, Exception? exception = null);
}
