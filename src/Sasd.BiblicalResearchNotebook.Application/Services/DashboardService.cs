using Sasd.BiblicalResearchNotebook.Application.Models;
using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.Application.Services;

/// <summary>
/// Creates dashboard information from the stored workspace.
/// </summary>
public sealed class DashboardService
{
    /// <summary>
    /// Creates a dashboard snapshot.
    /// </summary>
    /// <param name="state">The current workspace state.</param>
    /// <returns>Calculated dashboard data.</returns>
    public DashboardSnapshot CreateSnapshot(BiblicalResearchNotebookState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        var activeGoals = state.SpiritualGoals
            .Where(goal => goal.Status is not SpiritualGoalStatus.Completed and not SpiritualGoalStatus.Discarded)
            .ToList();

        return new DashboardSnapshot
        {
            ActiveGoalCount = activeGoals.Count,
            PrincipleCount = state.BiblicalPrinciples.Count,
            SourceCount = state.Sources.Count,
            NoteCount = state.Notes.Count,
            NextSteps = activeGoals
                .Select(goal => goal.NextStep)
                .Where(step => !string.IsNullOrWhiteSpace(step))
                .Take(5)
                .ToList(),
        };
    }
}
