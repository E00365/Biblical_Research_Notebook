using Sasd.BiblicalResearchNotebook.Application.Sources;
using Sasd.BiblicalResearchNotebook.Domain.Sources;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;
using Sasd.BiblicalResearchNotebook.Tests.TestDoubles;

namespace Sasd.BiblicalResearchNotebook.Tests.Application;

public sealed class SourceServiceTests
{
    [Fact]
    public void ConnectSource_ToPrinciple_AddsConnection()
    {
        var workspace = new ResearchWorkspace();
        var principle = BiblicalPrinciple.Create(Guid.Parse("cccccccc-0000-0000-0000-000000000001"), "Grundsatz", null, null, DateTime.UtcNow);
        workspace.BiblicalPrinciples.Add(principle);

        var service = new SourceService(new FixedClock(DateTime.UtcNow), new SequentialIdGenerator(
            Guid.Parse("cccccccc-0000-0000-0000-000000000002"),
            Guid.Parse("cccccccc-0000-0000-0000-000000000003")));

        var source = service.CreateSource(workspace, SourceType.WolLink, "WOL", "Jehovas Zeugen", "https://wol.jw.org/", "de");
        var connection = service.ConnectSource(workspace, source.Id, SourceConnectionOwnerType.BiblicalPrinciple, principle.Id, "Fundstelle", "Kommentar");

        Assert.Single(workspace.SourceConnections);
        Assert.Equal("Fundstelle", connection.LocationNote);
    }
}
