using Sasd.BiblicalResearchNotebook.Application.Services;

namespace Sasd.BiblicalResearchNotebook.Tests;

/// <summary>
/// Tests for dashboard metrics.
/// </summary>
public sealed class DashboardServiceTests
{
    /// <summary>
    /// The initial seed workspace should create a meaningful dashboard snapshot.
    /// </summary>
    [Fact]
    public void CreateSnapshot_UsesSeedData()
    {
        var state = SeedDataFactory.CreateInitialState();
        var service = new DashboardService();

        var dashboard = service.CreateSnapshot(state);

        Assert.Equal(1, dashboard.ActiveGoalCount);
        Assert.Equal(1, dashboard.PrincipleCount);
        Assert.Equal(1, dashboard.SourceCount);
        Assert.Equal(1, dashboard.NoteCount);
        Assert.NotEmpty(dashboard.NextSteps);
    }
}
