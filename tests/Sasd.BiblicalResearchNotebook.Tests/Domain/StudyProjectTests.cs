using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Study;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class StudyProjectTests
{
    [Fact]
    public void Create_WithValidData_CreatesProject()
    {
        var project = StudyProject.Create(Guid.NewGuid(), "Was ist das Königreich?", "Leitfrage", null, GoalPriority.Normal, "Bibelstellen sammeln", DateTime.UtcNow);

        Assert.Equal("Was ist das Königreich?", project.Title);
        Assert.Equal("Bibelstellen sammeln", project.NextStep);
    }
}
