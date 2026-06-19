using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;

namespace Sasd.BiblicalResearchNotebook.Tests.Infrastructure;

public sealed class AppDataPathProviderTests
{
    [Fact]
    public void GetWorkspaceFilePath_UsesDataFolder()
    {
        var provider = new AppDataPathProvider(Path.Combine("C:", "Temp", "BiblicalResearchNotebook"));

        var path = provider.GetWorkspaceFilePath();

        Assert.EndsWith(Path.Combine("data", "workspace.json"), path);
    }
}
