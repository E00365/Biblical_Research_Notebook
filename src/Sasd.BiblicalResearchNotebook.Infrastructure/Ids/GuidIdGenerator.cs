using Sasd.BiblicalResearchNotebook.Application.Abstractions;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.Ids;

/// <summary>
/// Default id generator based on Guid.NewGuid().
/// </summary>
public sealed class GuidIdGenerator : IIdGenerator
{
    /// <inheritdoc />
    public Guid NewId()
    {
        return Guid.NewGuid();
    }
}
