using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class SpiritualGoalTests
{
    [Fact]
    public void Create_WithValidData_CreatesGoal()
    {
        var now = new DateTime(2026, 6, 18, 10, 0, 0, DateTimeKind.Utc);
        var id = Guid.NewGuid();

        var goal = SpiritualGoal.Create(id, "Mehr Liebe zeigen", "Beschreibung", GoalPriority.High, "Liebe", "Kleiner Schritt", now);

        Assert.Equal(id, goal.Id);
        Assert.Equal("Mehr Liebe zeigen", goal.Title);
        Assert.Equal(GoalPriority.High, goal.Priority);
        Assert.Equal(now, goal.CreatedAtUtc);
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => SpiritualGoal.Create(Guid.NewGuid(), " ", null, GoalPriority.Normal, null, null, DateTime.UtcNow));
    }

    [Fact]
    public void Rename_UpdatesTitleAndTimestamp()
    {
        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var changed = created.AddDays(1);
        var goal = SpiritualGoal.Create(Guid.NewGuid(), "Alt", null, GoalPriority.Normal, null, null, created);

        goal.Rename("Neu", changed);

        Assert.Equal("Neu", goal.Title);
        Assert.Equal(changed, goal.UpdatedAtUtc);
    }
}
