using Sasd.BiblicalResearchNotebook.Application.Workspace;
using Sasd.BiblicalResearchNotebook.Infrastructure.JsonStorage;

namespace Sasd.BiblicalResearchNotebook.Tests.Infrastructure;

public sealed class JsonWorkspaceRepositoryTests
{
    [Fact]
    public async Task Load_WhenFileDoesNotExist_ReturnsEmptyWorkspace()
    {
        var tempDirectory = CreateTempDirectory();
        var filePath = Path.Combine(tempDirectory, "workspace.json");
        var repository = new JsonWorkspaceRepository(filePath);

        var workspace = await repository.LoadAsync();

        Assert.True(workspace.IsEmpty());
    }

    [Fact]
    public async Task SaveAndLoad_PreservesWorkspace()
    {
        var tempDirectory = CreateTempDirectory();
        var filePath = Path.Combine(tempDirectory, "workspace.json");
        var repository = new JsonWorkspaceRepository(filePath);
        var workspace = SeedWorkspaceFactory.Create();

        await repository.SaveAsync(workspace);
        var loaded = await repository.LoadAsync();

        Assert.NotEmpty(loaded.SpiritualGoals);
        Assert.NotEmpty(loaded.ScriptureReferences);
        Assert.Equal(workspace.SpiritualGoals[0].Title, loaded.SpiritualGoals[0].Title);
    }

    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "SASD-BRN-Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }
}
