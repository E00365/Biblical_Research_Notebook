using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Dashboard;

/// <summary>
/// Creates a gentle dashboard that focuses on goals, applications and reflections.
/// </summary>
public sealed class DashboardService
{
    /// <summary>Creates a dashboard snapshot from the current workspace.</summary>
    public DashboardSnapshot CreateSnapshot(ResearchWorkspace workspace)
    {
        var activeGoals = workspace.SpiritualGoals
            .Where(goal => goal.Status is SpiritualGoalStatus.Active or SpiritualGoalStatus.InPractice or SpiritualGoalStatus.ReviewLater)
            .OrderByDescending(goal => goal.Priority)
            .ThenBy(goal => goal.Title)
            .ToList();

        var nextApplications = workspace.PersonalApplications
            .Where(application => application.Status is not ApplicationStatus.Completed and not ApplicationStatus.Archived)
            .OrderBy(application => application.PlannedForUtc ?? DateTime.MaxValue)
            .ThenBy(application => application.ActionText)
            .ToList();

        var openReflections = workspace.ReflectionNotes
            .Where(note => note.Kind is ReflectionKind.Question or ReflectionKind.Review or ReflectionKind.Observation or ReflectionKind.Encouragement)
            .OrderByDescending(note => note.UpdatedAtUtc)
            .ToList();

        return new DashboardSnapshot(activeGoals, nextApplications, openReflections);
    }
}
