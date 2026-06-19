using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Curriculum;

/// <summary>
/// Represents a lesson inside a curriculum.
/// </summary>
public sealed class CurriculumLesson : EntityBase
{
    /// <summary>Gets or sets the curriculum id.</summary>
    public Guid CurriculumId { get; set; }

    /// <summary>Gets or sets the lesson number.</summary>
    public int LessonNumber { get; set; }

    /// <summary>Gets or sets the lesson title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the learning goal.</summary>
    public string LearningGoal { get; set; } = string.Empty;

    /// <summary>Gets or sets the lesson status.</summary>
    public LessonStatus Status { get; set; } = LessonStatus.NotStarted;

    /// <summary>Gets or sets the optional completion timestamp.</summary>
    public DateTime? CompletedAtUtc { get; set; }

    /// <summary>Creates a curriculum lesson.</summary>
    public static CurriculumLesson Create(Guid id, Guid curriculumId, int lessonNumber, string title, string? learningGoal, DateTime createdAtUtc)
    {
        var lesson = new CurriculumLesson
        {
            CurriculumId = Guard.NonEmptyGuid(curriculumId, nameof(curriculumId)),
            LessonNumber = Guard.Positive(lessonNumber, nameof(lessonNumber)),
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            LearningGoal = Guard.OptionalText(learningGoal),
            Status = LessonStatus.NotStarted
        };

        lesson.Initialize(id, createdAtUtc);
        return lesson;
    }

    /// <summary>Updates the learning goal.</summary>
    public void UpdateLearningGoal(string? learningGoal, DateTime changedAtUtc)
    {
        LearningGoal = Guard.OptionalText(learningGoal);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the lesson status.</summary>
    public void ChangeStatus(LessonStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }

    /// <summary>Marks the lesson as completed.</summary>
    public void MarkCompleted(DateTime completedAtUtc)
    {
        CompletedAtUtc = completedAtUtc;
        Status = LessonStatus.Completed;
        Touch(completedAtUtc);
    }
}
