namespace Sasd.BiblicalResearchNotebook.Application.Abstractions;

/// <summary>
/// Provides the current date and time.
/// </summary>
/// <remarks>
/// Abstracting the clock keeps tests deterministic.
/// </remarks>
public interface IClock
{
    /// <summary>
    /// Gets the current UTC date and time.
    /// </summary>
    DateTimeOffset UtcNow { get; }

    /// <summary>
    /// Gets the current local date.
    /// </summary>
    DateOnly Today { get; }
}
