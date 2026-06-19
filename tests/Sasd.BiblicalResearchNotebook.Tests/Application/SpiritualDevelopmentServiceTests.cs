using Sasd.BiblicalResearchNotebook.Application.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;
using Sasd.BiblicalResearchNotebook.Tests.TestDoubles;

namespace Sasd.BiblicalResearchNotebook.Tests.Application;

public sealed class SpiritualDevelopmentServiceTests
{
    [Fact]
    public void CreateGoal_AddsGoalToWorkspace()
    {
        var workspace = new ResearchWorkspace();
        var service = CreateService(Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001"));

        var goal = service.CreateGoal(workspace, "Mehr Vertrauen", null, GoalPriority.High, "Vertrauen", "Kleiner Schritt");

        Assert.Single(workspace.SpiritualGoals);
        Assert.Equal(goal.Id, workspace.SpiritualGoals[0].Id);
    }

    [Fact]
    public void AddApplicationForMissingGoal_ThrowsDomainException()
    {
        var workspace = new ResearchWorkspace();
        var service = CreateService(Guid.NewGuid());

        Assert.Throws<DomainException>(() => service.AddApplicationForGoal(workspace, Guid.NewGuid(), "Etwas tun"));
    }

    private static SpiritualDevelopmentService CreateService(Guid id)
    {
        return new SpiritualDevelopmentService(new FixedClock(new DateTime(2026, 6, 18, 0, 0, 0, DateTimeKind.Utc)), new SequentialIdGenerator(id));
    }
}
