using Sasd.BiblicalResearchNotebook.Application.Study;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Study;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;
using Sasd.BiblicalResearchNotebook.Tests.TestDoubles;

namespace Sasd.BiblicalResearchNotebook.Tests.Application;

public sealed class StudyServiceTests
{
    [Fact]
    public void ConnectScripture_ToPrinciple_StoresRoleAndContextNote()
    {
        var workspace = new ResearchWorkspace();
        var principle = BiblicalPrinciple.Create(Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001"), "Grundsatz", null, null, DateTime.UtcNow);
        workspace.BiblicalPrinciples.Add(principle);

        var scriptureId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002");
        var connectionId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000003");
        var service = new StudyService(new FixedClock(DateTime.UtcNow), new SequentialIdGenerator(scriptureId, connectionId));

        var scripture = service.CreateScriptureReference(workspace, "Römer 12:13", "Römer", 12, 13, null, null);
        var connection = service.ConnectScripture(workspace, scripture.Id, ScriptureConnectionOwnerType.BiblicalPrinciple, principle.Id, ScriptureRole.MainText, "Haupttext");

        Assert.Single(workspace.ScriptureConnections);
        Assert.Equal(ScriptureRole.MainText, connection.Role);
        Assert.Equal("Haupttext", connection.ContextNote);
    }
}
