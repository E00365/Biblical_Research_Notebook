using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

/// <summary>
/// Represents a personal reflection note for a goal, principle, topic, scripture, source or study item.
/// </summary>
public sealed class ReflectionNote : EntityBase
{
    /// <summary>Gets or sets the type of the owning object.</summary>
    public ReflectionOwnerType OwnerType { get; set; }

    /// <summary>Gets or sets the owning object id.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets the kind of reflection.</summary>
    public ReflectionKind Kind { get; set; }

    /// <summary>Gets or sets the reflection title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the reflection body as markdown.</summary>
    public string BodyMarkdown { get; set; } = string.Empty;

    /// <summary>Creates a reflection note.</summary>
    public static ReflectionNote Create(
        Guid id,
        ReflectionOwnerType ownerType,
        Guid ownerId,
        ReflectionKind kind,
        string title,
        string? bodyMarkdown,
        DateTime createdAtUtc)
    {
        var note = new ReflectionNote
        {
            OwnerType = ownerType,
            OwnerId = Guard.NonEmptyGuid(ownerId, nameof(ownerId)),
            Kind = kind,
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            BodyMarkdown = Guard.OptionalText(bodyMarkdown)
        };

        note.Initialize(id, createdAtUtc);
        return note;
    }

    /// <summary>Updates the title.</summary>
    public void UpdateTitle(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the markdown body.</summary>
    public void UpdateBody(string? bodyMarkdown, DateTime changedAtUtc)
    {
        BodyMarkdown = Guard.OptionalText(bodyMarkdown);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the reflection kind.</summary>
    public void ChangeKind(ReflectionKind kind, DateTime changedAtUtc)
    {
        Kind = kind;
        Touch(changedAtUtc);
    }
}
