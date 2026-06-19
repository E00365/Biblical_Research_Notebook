using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.SpiritualDevelopment;

/// <summary>
/// Application service for goals, principles, personal applications and reflections.
/// </summary>
public sealed class SpiritualDevelopmentService
{
    private readonly IClock _clock;
    private readonly IIdGenerator _idGenerator;

    /// <summary>Creates a new service instance.</summary>
    public SpiritualDevelopmentService(IClock clock, IIdGenerator idGenerator)
    {
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>Creates and adds a spiritual goal to the workspace.</summary>
    public SpiritualGoal CreateGoal(ResearchWorkspace workspace, string title, string? description, GoalPriority priority, string? desiredQuality, string? nextStep)
    {
        var goal = SpiritualGoal.Create(_idGenerator.NewId(), title, description, priority, desiredQuality, nextStep, _clock.UtcNow);
        goal.ChangeStatus(SpiritualGoalStatus.Active, _clock.UtcNow);
        workspace.SpiritualGoals.Add(goal);
        return goal;
    }

    /// <summary>Creates and adds a biblical principle.</summary>
    public BiblicalPrinciple CreatePrinciple(ResearchWorkspace workspace, string title, string? shortStatement, string? explanation)
    {
        var principle = BiblicalPrinciple.Create(_idGenerator.NewId(), title, shortStatement, explanation, _clock.UtcNow);
        principle.ChangeStatus(PrincipleStatus.UnderStudy, _clock.UtcNow);
        workspace.BiblicalPrinciples.Add(principle);
        return principle;
    }

    /// <summary>Adds a personal application for an existing goal.</summary>
    public PersonalApplication AddApplicationForGoal(ResearchWorkspace workspace, Guid goalId, string actionText)
    {
        EnsureGoalExists(workspace, goalId);
        var application = PersonalApplication.CreateForGoal(_idGenerator.NewId(), goalId, actionText, _clock.UtcNow);
        workspace.PersonalApplications.Add(application);
        return application;
    }

    /// <summary>Adds a personal application for an existing principle.</summary>
    public PersonalApplication AddApplicationForPrinciple(ResearchWorkspace workspace, Guid principleId, string actionText)
    {
        EnsurePrincipleExists(workspace, principleId);
        var application = PersonalApplication.CreateForPrinciple(_idGenerator.NewId(), principleId, actionText, _clock.UtcNow);
        workspace.PersonalApplications.Add(application);
        return application;
    }

    /// <summary>Adds a reflection note.</summary>
    public ReflectionNote AddReflection(ResearchWorkspace workspace, ReflectionOwnerType ownerType, Guid ownerId, ReflectionKind kind, string title, string? bodyMarkdown)
    {
        ValidateReflectionOwner(workspace, ownerType, ownerId);
        var note = ReflectionNote.Create(_idGenerator.NewId(), ownerType, ownerId, kind, title, bodyMarkdown, _clock.UtcNow);
        workspace.ReflectionNotes.Add(note);
        return note;
    }

    /// <summary>Ensures that a goal exists.</summary>
    public void EnsureGoalExists(ResearchWorkspace workspace, Guid goalId)
    {
        if (!workspace.SpiritualGoals.Any(goal => goal.Id == goalId))
        {
            throw new DomainException("The referenced spiritual goal does not exist.");
        }
    }

    /// <summary>Ensures that a principle exists.</summary>
    public void EnsurePrincipleExists(ResearchWorkspace workspace, Guid principleId)
    {
        if (!workspace.BiblicalPrinciples.Any(principle => principle.Id == principleId))
        {
            throw new DomainException("The referenced biblical principle does not exist.");
        }
    }

    private static void ValidateReflectionOwner(ResearchWorkspace workspace, ReflectionOwnerType ownerType, Guid ownerId)
    {
        var exists = ownerType switch
        {
            ReflectionOwnerType.SpiritualGoal => workspace.SpiritualGoals.Any(item => item.Id == ownerId),
            ReflectionOwnerType.BiblicalPrinciple => workspace.BiblicalPrinciples.Any(item => item.Id == ownerId),
            ReflectionOwnerType.StudyProject => workspace.StudyProjects.Any(item => item.Id == ownerId),
            ReflectionOwnerType.CurriculumLesson => workspace.CurriculumLessons.Any(item => item.Id == ownerId),
            ReflectionOwnerType.Topic => workspace.Topics.Any(item => item.Id == ownerId),
            ReflectionOwnerType.ScriptureReference => workspace.ScriptureReferences.Any(item => item.Id == ownerId),
            ReflectionOwnerType.SourceReference => workspace.SourceReferences.Any(item => item.Id == ownerId),
            _ => false
        };

        if (!exists)
        {
            throw new DomainException("The referenced reflection owner does not exist.");
        }
    }
}
