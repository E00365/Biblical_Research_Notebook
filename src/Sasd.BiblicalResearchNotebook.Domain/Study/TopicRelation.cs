using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Represents a free relationship between two topics.
/// </summary>
public sealed class TopicRelation : EntityBase
{
    /// <summary>Gets or sets the source topic id.</summary>
    public Guid FromTopicId { get; set; }

    /// <summary>Gets or sets the target topic id.</summary>
    public Guid ToTopicId { get; set; }

    /// <summary>Gets or sets the relationship type.</summary>
    public TopicRelationType RelationType { get; set; }

    /// <summary>Gets or sets an explanatory comment.</summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>Creates a topic relation.</summary>
    public static TopicRelation Create(Guid id, Guid fromTopicId, Guid toTopicId, TopicRelationType relationType, string? comment, DateTime createdAtUtc)
    {
        if (fromTopicId == toTopicId)
        {
            throw new DomainException("A topic relation needs two different topics.");
        }

        var relation = new TopicRelation
        {
            FromTopicId = Guard.NonEmptyGuid(fromTopicId, nameof(fromTopicId)),
            ToTopicId = Guard.NonEmptyGuid(toTopicId, nameof(toTopicId)),
            RelationType = relationType,
            Comment = Guard.OptionalText(comment)
        };

        relation.Initialize(id, createdAtUtc);
        return relation;
    }

    /// <summary>Changes the relation type.</summary>
    public void ChangeRelationType(TopicRelationType relationType, DateTime changedAtUtc)
    {
        RelationType = relationType;
        Touch(changedAtUtc);
    }

    /// <summary>Updates the relation comment.</summary>
    public void UpdateComment(string? comment, DateTime changedAtUtc)
    {
        Comment = Guard.OptionalText(comment);
        Touch(changedAtUtc);
    }
}
