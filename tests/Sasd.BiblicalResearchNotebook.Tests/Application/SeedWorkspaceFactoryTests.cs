using Sasd.BiblicalResearchNotebook.Application.Workspace;

namespace Sasd.BiblicalResearchNotebook.Tests.Application;

public sealed class SeedWorkspaceFactoryTests
{
    [Fact]
    public void Create_ReturnsConsistentWorkspace()
    {
        var workspace = SeedWorkspaceFactory.Create();

        Assert.NotEmpty(workspace.SpiritualGoals);
        Assert.NotEmpty(workspace.BiblicalPrinciples);
        Assert.NotEmpty(workspace.ScriptureReferences);
        Assert.NotEmpty(workspace.ScriptureConnections);
        Assert.All(workspace.ScriptureConnections, connection => Assert.Contains(workspace.ScriptureReferences, scripture => scripture.Id == connection.ScriptureReferenceId));
    }
}
