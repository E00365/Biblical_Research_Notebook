using Sasd.BiblicalResearchNotebook.Domain.Entities;
using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.Tests;

/// <summary>
/// Tests for personal spiritual goals.
/// </summary>
public sealed class SpiritualGoalTests
{
    /// <summary>
    /// Creating a goal should initialize it as in progress.
    /// </summary>
    [Fact]
    public void Create_InitializesGoalAsInProgress()
    {
        var goal = SpiritualGoal.Create("Mehr Liebe zeigen", "Ich möchte praktischer helfen.");

        Assert.Equal("Mehr Liebe zeigen", goal.Title);
        Assert.Equal(SpiritualGoalStatus.InProgress, goal.Status);
    }

    /// <summary>
    /// Completing a goal should store the completion date.
    /// </summary>
    [Fact]
    public void Complete_StoresCompletionDate()
    {
        var goal = SpiritualGoal.Create("Heiligkeit besser verstehen", "Begriff und Anwendung studieren.");
        var date = new DateOnly(2026, 5, 11);

        goal.Complete(date);

        Assert.Equal(SpiritualGoalStatus.Completed, goal.Status);
        Assert.Equal(date, goal.CompletedOn);
    }
}
