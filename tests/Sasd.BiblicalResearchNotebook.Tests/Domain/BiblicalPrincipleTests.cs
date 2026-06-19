using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class BiblicalPrincipleTests
{
    [Fact]
    public void Create_WithValidData_CreatesPrinciple()
    {
        var principle = BiblicalPrinciple.Create(Guid.NewGuid(), "Gastfreundschaft", "Praktische Liebe", "Erklärung", DateTime.UtcNow);

        Assert.Equal("Gastfreundschaft", principle.Title);
        Assert.Equal(PrincipleStatus.Draft, principle.Status);
    }

    [Fact]
    public void UpdateExplanation_ChangesText()
    {
        var now = DateTime.UtcNow;
        var principle = BiblicalPrinciple.Create(Guid.NewGuid(), "Titel", null, null, now);

        principle.UpdateExplanation("Neue Erklärung", now.AddMinutes(1));

        Assert.Equal("Neue Erklärung", principle.Explanation);
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => BiblicalPrinciple.Create(Guid.NewGuid(), string.Empty, null, null, DateTime.UtcNow));
    }
}
