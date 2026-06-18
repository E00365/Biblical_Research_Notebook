using Sasd.BiblicalResearchNotebook.Domain.ValueObjects;

namespace Sasd.BiblicalResearchNotebook.Tests;

/// <summary>
/// Tests for scripture reference value objects.
/// </summary>
public sealed class ScriptureReferenceTests
{
    /// <summary>
    /// A display reference should be kept exactly as the user entered it, except for trimming.
    /// </summary>
    [Fact]
    public void FromDisplayReference_TrimsReference()
    {
        var reference = ScriptureReference.FromDisplayReference("  Römer 12:13  ");

        Assert.Equal("Römer 12:13", reference.DisplayReference);
    }

    /// <summary>
    /// Empty scripture references are not useful and should be rejected.
    /// </summary>
    [Fact]
    public void FromDisplayReference_RejectsEmptyReference()
    {
        Assert.Throws<ArgumentException>(() => ScriptureReference.FromDisplayReference("   "));
    }
}
