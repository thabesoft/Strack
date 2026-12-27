using System.Collections.Concurrent;
using System.Security.Cryptography;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.Infos;

namespace ThabeSoft.Strack.Repositories.InMemory;


internal sealed class InMemorySourceRepository : ISourceRepository
{
    private readonly ConcurrentDictionary<SourceId, Source> _sources = [];
    private readonly ConcurrentDictionary<XingZheSourceInfo, Source> _xingzhe = [];

    public ValueTask<Source> GetByIdAsync(
        SourceId id,
        CancellationToken cancellationToken = default)
    {
        if (_sources.TryGetValue(id, out var source))
            return ValueTask.FromResult(source);

        throw new InvalidOperationException($"来源不存在: {id}");
    }

    public ValueTask<Source> GetOrCreateAsync(
        XingZheSourceInfo info,
        CancellationToken cancellationToken = default)
    {
        if (_xingzhe.TryGetValue(info, out var source))
            return ValueTask.FromResult(source);

        source = Source.Create(SourceId.Create(), info);
        _xingzhe[info] = source;
        _sources[source.Id] = source;

        return ValueTask.FromResult(source);
    }
}
