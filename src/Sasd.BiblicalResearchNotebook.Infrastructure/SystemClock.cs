using Sasd.BiblicalResearchNotebook.Application.Abstractions;

namespace Sasd.BiblicalResearchNotebook.Infrastructure;

/// <summary>
/// Default system clock implementation.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    /// <inheritdoc />
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
}
