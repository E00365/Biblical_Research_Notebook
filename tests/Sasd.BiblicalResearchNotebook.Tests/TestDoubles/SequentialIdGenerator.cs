using Sasd.BiblicalResearchNotebook.Application.Abstractions;

namespace Sasd.BiblicalResearchNotebook.Tests.TestDoubles;

public sealed class SequentialIdGenerator : IIdGenerator
{
    private readonly Queue<Guid> _ids;

    public SequentialIdGenerator(params Guid[] ids)
    {
        _ids = new Queue<Guid>(ids);
    }

    public Guid NewId()
    {
        return _ids.Count > 0 ? _ids.Dequeue() : Guid.NewGuid();
    }
}
