namespace Sasd.BiblicalResearchNotebook.Domain.Common;

/// <summary>
/// Base class for persisted domain entities with stable identity and timestamps.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Gets or sets the stable technical identifier of the entity.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp at which this entity was created.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the last meaningful change.
    /// </summary>
    public DateTime UpdatedAtUtc { get; set; }

    /// <summary>
    /// Initializes the entity metadata for a newly created entity.
    /// </summary>
    protected void Initialize(Guid id, DateTime createdAtUtc)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("An entity id must not be empty.");
        }

        Id = id;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    /// <summary>
    /// Updates the last modified timestamp.
    /// </summary>
    public void Touch(DateTime changedAtUtc)
    {
        UpdatedAtUtc = changedAtUtc;
    }
}
