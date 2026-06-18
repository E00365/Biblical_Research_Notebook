namespace Sasd.BiblicalResearchNotebook.Domain.Common;

/// <summary>
/// Base class for all persisted domain entities.
/// </summary>
/// <remarks>
/// The first implementation intentionally keeps the model simple. The application is local-first and
/// uses stable identifiers so that later exports, backups and cross-links remain reliable.
/// </remarks>
public abstract class Entity
{
    /// <summary>
    /// Gets or sets the stable technical identifier of the entity.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the creation timestamp in UTC.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the last update timestamp in UTC.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Updates <see cref="UpdatedAt"/> to the current UTC timestamp.
    /// </summary>
    public void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
