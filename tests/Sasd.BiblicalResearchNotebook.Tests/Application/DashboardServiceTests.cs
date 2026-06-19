using Sasd.BiblicalResearchNotebook.Application.Dashboard;
using Sasd.BiblicalResearchNotebook.Application.Workspace;

namespace Sasd.BiblicalResearchNotebook.Tests.Application;

public sealed class DashboardServiceTests
{
    [Fact]
    public void CreateSnapshot_ReturnsActiveGoals()
    {
        var workspace = SeedWorkspaceFactory.Create();
        var service = new DashboardService();

        var snapshot = service.CreateSnapshot(workspace);

        Assert.NotEmpty(snapshot.ActiveGoals);
        Assert.NotEmpty(snapshot.NextApplications);
    }
}
