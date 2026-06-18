using Sasd.BiblicalResearchNotebook.Domain.Entities;
using Sasd.BiblicalResearchNotebook.Domain.Enums;
using Sasd.BiblicalResearchNotebook.Domain.ValueObjects;

namespace Sasd.BiblicalResearchNotebook.Tests;

/// <summary>
/// Tests for biblical principles.
/// </summary>
public sealed class BiblicalPrincipleTests
{
    /// <summary>
    /// A principle can have scripture references with roles and explanatory comments.
    /// </summary>
    [Fact]
    public void AddScripture_AddsRoleAndComment()
    {
        var principle = BiblicalPrinciple.Create(
            "Gastfreundschaft ist praktische Liebe",
            "Gastfreundschaft zeigt Liebe durch konkrete Aufmerksamkeit.");

        principle.AddScripture(
            ScriptureReference.FromDisplayReference("Römer 12:13"),
            ScriptureReferenceRole.MainSupport,
            "Direkte Aufforderung.");

        var link = Assert.Single(principle.ScriptureLinks);
        Assert.Equal("Römer 12:13", link.Scripture.DisplayReference);
        Assert.Equal(ScriptureReferenceRole.MainSupport, link.Role);
        Assert.Equal("Direkte Aufforderung.", link.Comment);
    }

    /// <summary>
    /// Topic tags should not be duplicated by different casing.
    /// </summary>
    [Fact]
    public void AddTopicTag_IgnoresDuplicatesCaseInsensitive()
    {
        var principle = BiblicalPrinciple.Create("Liebe", "Liebe zeigt sich praktisch.");

        principle.AddTopicTag("Liebe");
        principle.AddTopicTag("liebe");

        Assert.Single(principle.TopicTags);
    }
}
