using Sasd.BiblicalResearchNotebook.Domain.Sources;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class SourceReferenceTests
{
    [Fact]
    public void Create_WithLink_CreatesSource()
    {
        var source = SourceReference.Create(Guid.NewGuid(), SourceType.WolLink, "WOL", "Jehovas Zeugen", "https://wol.jw.org/", "de", DateTime.UtcNow);

        Assert.Equal(SourceType.WolLink, source.Type);
        Assert.Equal("https://wol.jw.org/", source.Url);
    }
}
