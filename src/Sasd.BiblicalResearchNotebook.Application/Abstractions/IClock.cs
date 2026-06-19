namespace Sasd.BiblicalResearchNotebook.Application.Abstractions;

/// <summary>
/// Provides the current UTC time and makes time-dependent code testable.
/// </summary>
public interface IClock
{
    /// <summary>Gets the current UTC time.</summary>
    DateTime UtcNow { get; }
}
