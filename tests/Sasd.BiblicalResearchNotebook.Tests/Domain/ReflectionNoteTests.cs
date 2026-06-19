using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

namespace Sasd.BiblicalResearchNotebook.Tests.Domain;

public sealed class ReflectionNoteTests
{
    [Fact]
    public void UpdateBody_ChangesMarkdown()
    {
        var note = ReflectionNote.Create(Guid.NewGuid(), ReflectionOwnerType.SpiritualGoal, Guid.NewGuid(), ReflectionKind.Question, "Frage", "Alt", DateTime.UtcNow);

        note.UpdateBody("Neu", DateTime.UtcNow.AddMinutes(1));

        Assert.Equal("Neu", note.BodyMarkdown);
    }
}
