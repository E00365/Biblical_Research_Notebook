using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Study;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class ScriptureReferenceTests
{
    [Fact]
    public void Create_WithManualReference_CreatesReference()
    {
        var reference = ScriptureReference.Create(Guid.NewGuid(), "Römer 12:13", "Römer", 12, 13, null, null, DateTime.UtcNow);

        Assert.Equal("Römer 12:13", reference.DisplayReference);
        Assert.Equal(12, reference.ChapterFrom);
        Assert.Equal(13, reference.VerseFrom);
    }

    [Fact]
    public void Create_WithEmptyBook_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => ScriptureReference.Create(Guid.NewGuid(), "Römer 12:13", " ", 12, 13, null, null, DateTime.UtcNow));
    }
}
