using Sasd.BiblicalResearchNotebook.Application.Services;
using Sasd.BiblicalResearchNotebook.Infrastructure;

namespace Sasd.BiblicalResearchNotebook.Tests;

/// <summary>
/// Tests for the first JSON persistence implementation.
/// </summary>
public sealed class JsonWorkspaceRepositoryTests
{
    /// <summary>
    /// A saved workspace should be readable again.
    /// </summary>
    [Fact]
    public async Task SaveAndLoadAsync_RoundTripsWorkspace()
    {
        var directory = Path.Combine(Path.GetTempPath(), "sasd-brn-tests", Guid.NewGuid().ToString("N"));
        var filePath = Path.Combine(directory, "workspace.json");
        var repository = new JsonWorkspaceRepository(filePath);
        var state = SeedDataFactory.CreateInitialState();

        await repository.SaveAsync(state);
        var loaded = await repository.LoadAsync();

        Assert.Single(loaded.SpiritualGoals);
        Assert.Single(loaded.BiblicalPrinciples);
        Assert.Single(loaded.Sources);
        Assert.Single(loaded.Notes);
    }
}
