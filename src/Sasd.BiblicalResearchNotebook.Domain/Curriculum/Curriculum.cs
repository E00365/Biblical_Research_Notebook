using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Curriculum;

/// <summary>
/// Represents a learning curriculum or personal study course.
/// </summary>
public sealed class Curriculum : EntityBase
{
    /// <summary>Gets or sets the curriculum title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional subtitle.</summary>
    public string Subtitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public CurriculumStatus Status { get; set; } = CurriculumStatus.Draft;

    /// <summary>Creates a curriculum.</summary>
    public static Curriculum Create(Guid id, string title, string? subtitle, string? description, DateTime createdAtUtc)
    {
        var curriculum = new Curriculum
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            Subtitle = Guard.OptionalText(subtitle),
            Description = Guard.OptionalText(description),
            Status = CurriculumStatus.Draft
        };

        curriculum.Initialize(id, createdAtUtc);
        return curriculum;
    }

    /// <summary>Renames the curriculum.</summary>
    public void Rename(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the description.</summary>
    public void UpdateDescription(string? description, DateTime changedAtUtc)
    {
        Description = Guard.OptionalText(description);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the status.</summary>
    public void ChangeStatus(CurriculumStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }
}
