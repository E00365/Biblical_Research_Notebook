using Sasd.BiblicalResearchNotebook.Application.Search;
using Sasd.BiblicalResearchNotebook.Application.Workspace;

namespace Sasd.BiblicalResearchNotebook.Tests.Application;

public sealed class SearchServiceTests
{
    [Fact]
    public void Search_FindsGoalByTitle()
    {
        var workspace = SeedWorkspaceFactory.Create();
        var service = new SearchService();

        var results = service.Search(workspace, "Gastfreundschaft");

        Assert.Contains(results, result => result.Type == SearchResultType.SpiritualGoal);
        Assert.Contains(results, result => result.Type == SearchResultType.Topic);
    }
}
