using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Represents a sub-question inside a study project.
/// </summary>
public sealed class StudyQuestion : EntityBase
{
    /// <summary>Gets or sets the study project id.</summary>
    public Guid StudyProjectId { get; set; }

    /// <summary>Gets or sets the question text.</summary>
    public string QuestionText { get; set; } = string.Empty;

    /// <summary>Gets or sets the question status.</summary>
    public StudyQuestionStatus Status { get; set; } = StudyQuestionStatus.Open;

    /// <summary>Gets or sets a preliminary answer.</summary>
    public string PreliminaryAnswer { get; set; } = string.Empty;

    /// <summary>Creates a study question.</summary>
    public static StudyQuestion Create(Guid id, Guid studyProjectId, string questionText, string? preliminaryAnswer, DateTime createdAtUtc)
    {
        var question = new StudyQuestion
        {
            StudyProjectId = Guard.NonEmptyGuid(studyProjectId, nameof(studyProjectId)),
            QuestionText = Guard.AgainstNullOrWhiteSpace(questionText, nameof(questionText)),
            PreliminaryAnswer = Guard.OptionalText(preliminaryAnswer),
            Status = StudyQuestionStatus.Open
        };

        question.Initialize(id, createdAtUtc);
        return question;
    }

    /// <summary>Updates the question text.</summary>
    public void UpdateQuestionText(string questionText, DateTime changedAtUtc)
    {
        QuestionText = Guard.AgainstNullOrWhiteSpace(questionText, nameof(questionText));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the preliminary answer.</summary>
    public void UpdatePreliminaryAnswer(string? preliminaryAnswer, DateTime changedAtUtc)
    {
        PreliminaryAnswer = Guard.OptionalText(preliminaryAnswer);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the question status.</summary>
    public void ChangeStatus(StudyQuestionStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }
}
