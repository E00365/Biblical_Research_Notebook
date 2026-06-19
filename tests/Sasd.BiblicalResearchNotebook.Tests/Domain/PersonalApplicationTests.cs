using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class PersonalApplicationTests
{
    [Fact]
    public void MarkCompleted_SetsStatusAndCompletedDate()
    {
        var id = Guid.NewGuid();
        var goalId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var application = PersonalApplication.CreateForGoal(id, goalId, "Jemanden ermuntern", now);

        application.MarkCompleted("Es war ermunternd.", now.AddHours(1));

        Assert.Equal(ApplicationStatus.Completed, application.Status);
        Assert.NotNull(application.CompletedAtUtc);
        Assert.Equal("Es war ermunternd.", application.ResultReflection);
    }
}
