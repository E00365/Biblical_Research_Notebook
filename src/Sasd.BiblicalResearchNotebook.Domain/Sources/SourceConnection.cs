using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Sources;

/// <summary>
/// Connects a source to another domain object while keeping source data and own thoughts separated.
/// </summary>
public sealed class SourceConnection : EntityBase
{
    /// <summary>Gets or sets the connected source id.</summary>
    public Guid SourceReferenceId { get; set; }

    /// <summary>Gets or sets the owner type.</summary>
    public SourceConnectionOwnerType OwnerType { get; set; }

    /// <summary>Gets or sets the owner id.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets a location note such as page, paragraph, minute or link section.</summary>
    public string LocationNote { get; set; } = string.Empty;

    /// <summary>Gets or sets a personal comment about this connection.</summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>Creates a source connection.</summary>
    public static SourceConnection Create(Guid id, Guid sourceReferenceId, SourceConnectionOwnerType ownerType, Guid ownerId, string? locationNote, string? comment, DateTime createdAtUtc)
    {
        var connection = new SourceConnection
        {
            SourceReferenceId = Guard.NonEmptyGuid(sourceReferenceId, nameof(sourceReferenceId)),
            OwnerType = ownerType,
            OwnerId = Guard.NonEmptyGuid(ownerId, nameof(ownerId)),
            LocationNote = Guard.OptionalText(locationNote),
            Comment = Guard.OptionalText(comment)
        };

        connection.Initialize(id, createdAtUtc);
        return connection;
    }

    /// <summary>Updates the location note.</summary>
    public void UpdateLocationNote(string? locationNote, DateTime changedAtUtc)
    {
        LocationNote = Guard.OptionalText(locationNote);
        Touch(changedAtUtc);
    }

    /// <summary>Updates the comment.</summary>
    public void UpdateComment(string? comment, DateTime changedAtUtc)
    {
        Comment = Guard.OptionalText(comment);
        Touch(changedAtUtc);
    }
}
