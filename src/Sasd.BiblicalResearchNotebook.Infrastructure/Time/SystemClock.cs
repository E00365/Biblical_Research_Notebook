using Sasd.BiblicalResearchNotebook.Application.Abstractions;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.Time;

/// <summary>
/// System clock implementation for production code.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <inheritdoc />
    public DateTime UtcNow => DateTime.UtcNow;
}
