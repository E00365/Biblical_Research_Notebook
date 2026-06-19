using Sasd.BiblicalResearchNotebook.Application.Abstractions;

namespace Sasd.BiblicalResearchNotebook.Tests.TestDoubles;

public sealed class FixedClock : IClock
{
    public FixedClock(DateTime utcNow)
    {
        UtcNow = utcNow;
    }

    public DateTime UtcNow { get; }
}
