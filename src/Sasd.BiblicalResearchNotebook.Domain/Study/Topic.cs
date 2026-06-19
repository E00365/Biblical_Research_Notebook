using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Represents a study topic or subtopic.
/// </summary>
public sealed class Topic : EntityBase
{
    /// <summary>Gets or sets the optional parent topic id.</summary>
    public Guid? ParentTopicId { get; set; }

    /// <summary>Gets or sets the topic title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets a short topic summary.</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>Gets or sets the topic status.</summary>
    public TopicStatus Status { get; set; } = TopicStatus.Draft;

    /// <summary>Creates a new topic.</summary>
    public static Topic Create(Guid id, Guid? parentTopicId, string title, string? summary, DateTime createdAtUtc)
    {
        var topic = new Topic
        {
            ParentTopicId = parentTopicId,
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            Summary = Guard.OptionalText(summary),
            Status = TopicStatus.Draft
        };

        topic.Initialize(id, createdAtUtc);
        return topic;
    }

    /// <summary>Renames the topic.</summary>
    public void Rename(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Moves the topic to a new parent topic.</summary>
    public void MoveToParent(Guid? parentTopicId, DateTime changedAtUtc)
    {
        if (parentTopicId == Id)
        {
            throw new DomainException("A topic cannot be its own parent.");
        }

        ParentTopicId = parentTopicId;
        Touch(changedAtUtc);
    }

    /// <summary>Updates the summary.</summary>
    public void UpdateSummary(string? summary, DateTime changedAtUtc)
    {
        Summary = Guard.OptionalText(summary);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the status.</summary>
    public void ChangeStatus(TopicStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }
}
