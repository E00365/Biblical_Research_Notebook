using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Study;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Study;

/// <summary>
/// Application service for topics, scripture references and study projects.
/// </summary>
public sealed class StudyService
{
    private readonly IClock _clock;
    private readonly IIdGenerator _idGenerator;

    /// <summary>Creates a study service.</summary>
    public StudyService(IClock clock, IIdGenerator idGenerator)
    {
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>Creates a topic.</summary>
    public Topic CreateTopic(ResearchWorkspace workspace, Guid? parentTopicId, string title, string? summary)
    {
        if (parentTopicId.HasValue && !workspace.Topics.Any(topic => topic.Id == parentTopicId.Value))
        {
            throw new DomainException("The parent topic does not exist.");
        }

        var topic = Topic.Create(_idGenerator.NewId(), parentTopicId, title, summary, _clock.UtcNow);
        topic.ChangeStatus(TopicStatus.Active, _clock.UtcNow);
        workspace.Topics.Add(topic);
        return topic;
    }

    /// <summary>Creates a scripture reference.</summary>
    public ScriptureReference CreateScriptureReference(ResearchWorkspace workspace, string displayReference, string bookName, int chapterFrom, int? verseFrom, int? chapterTo, int? verseTo)
    {
        var scripture = ScriptureReference.Create(_idGenerator.NewId(), displayReference, bookName, chapterFrom, verseFrom, chapterTo, verseTo, _clock.UtcNow);
        workspace.ScriptureReferences.Add(scripture);
        return scripture;
    }

    /// <summary>Connects a scripture reference to another object.</summary>
    public ScriptureConnection ConnectScripture(ResearchWorkspace workspace, Guid scriptureReferenceId, ScriptureConnectionOwnerType ownerType, Guid ownerId, ScriptureRole role, string? contextNote)
    {
        if (!workspace.ScriptureReferences.Any(scripture => scripture.Id == scriptureReferenceId))
        {
            throw new DomainException("The referenced scripture does not exist.");
        }

        EnsureScriptureOwnerExists(workspace, ownerType, ownerId);

        var connection = ScriptureConnection.Create(_idGenerator.NewId(), scriptureReferenceId, ownerType, ownerId, role, contextNote, _clock.UtcNow);
        workspace.ScriptureConnections.Add(connection);
        return connection;
    }

    /// <summary>Creates a study project.</summary>
    public StudyProject CreateStudyProject(ResearchWorkspace workspace, string title, string? guidingQuestion, string? summary, GoalPriority priority, string? nextStep)
    {
        var project = StudyProject.Create(_idGenerator.NewId(), title, guidingQuestion, summary, priority, nextStep, _clock.UtcNow);
        project.ChangeStatus(StudyProjectStatus.Active, _clock.UtcNow);
        workspace.StudyProjects.Add(project);
        return project;
    }

    /// <summary>Adds a question to an existing study project.</summary>
    public StudyQuestion AddStudyQuestion(ResearchWorkspace workspace, Guid studyProjectId, string questionText, string? preliminaryAnswer)
    {
        if (!workspace.StudyProjects.Any(project => project.Id == studyProjectId))
        {
            throw new DomainException("The referenced study project does not exist.");
        }

        var question = StudyQuestion.Create(_idGenerator.NewId(), studyProjectId, questionText, preliminaryAnswer, _clock.UtcNow);
        workspace.StudyQuestions.Add(question);
        return question;
    }

    private static void EnsureScriptureOwnerExists(ResearchWorkspace workspace, ScriptureConnectionOwnerType ownerType, Guid ownerId)
    {
        var exists = ownerType switch
        {
            ScriptureConnectionOwnerType.SpiritualGoal => workspace.SpiritualGoals.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.BiblicalPrinciple => workspace.BiblicalPrinciples.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.Topic => workspace.Topics.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.StudyProject => workspace.StudyProjects.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.CurriculumLesson => workspace.CurriculumLessons.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.GlossaryTerm => workspace.GlossaryTerms.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.ChronologyEvent => workspace.ChronologyEvents.Any(item => item.Id == ownerId),
            ScriptureConnectionOwnerType.ArchaeologicalFind => workspace.ArchaeologicalFinds.Any(item => item.Id == ownerId),
            _ => false
        };

        if (!exists)
        {
            throw new DomainException("The scripture connection owner does not exist.");
        }
    }
}
