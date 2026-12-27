using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Repositories.InMemory;


internal sealed class InMemorySourceRepository(
    IServiceProvider serviceProvider
    ) : ISourceRepository,
    IInMemorySourceRepositoryAccessor
{
    private readonly ConcurrentDictionary<SourceId, Source> _sources = [];

    public ValueTask<Source> GetByIdAsync(
        SourceId id,
        CancellationToken cancellationToken = default)
    {
        if (_sources.TryGetValue(id, out var source))
            return ValueTask.FromResult(source);

        throw new InvalidOperationException($"来源不存在: {id}");
    }

    public ValueTask<Source> GetOrCreateAsync(
        SourceInfo info,
        CancellationToken cancellationToken = default)
    {
        var sourceCreation = serviceProvider
            .GetServices<ISourceCreationStrategy>()
            .FirstOrDefault(x => x.CanHandle(info))
            ?? throw new NotSupportedException($"不支持创建的来源信息: {info}");

        return sourceCreation.GetOrCreateAsync(info, cancellationToken);
    }

    void IInMemorySourceRepositoryAccessor.Add(Source source)
    {
        _sources[source.Id] = source;
    }
}


internal interface ISourceCreationStrategy
{
    bool CanHandle(SourceInfo info);

    ValueTask<Source> GetOrCreateAsync(
        SourceInfo info,
        CancellationToken cancellationToken = default);
}

internal interface IInMemorySourceRepositoryAccessor
{
    void Add(Source source);
}

internal sealed class InMemorySourceRepository<TSourceInfo>(
        IInMemorySourceRepositoryAccessor accessor
    ) : ISourceCreationStrategy
    where TSourceInfo : SourceInfo
{
    private readonly ConcurrentDictionary<TSourceInfo, Source> _sources = [];

    public bool CanHandle(SourceInfo info)
    {
        return info is TSourceInfo;
    }

    public ValueTask<Source> GetOrCreateAsync(
        SourceInfo info,
        CancellationToken cancellationToken)
    {
        if (info is not TSourceInfo tInfo)
            throw new NotSupportedException("不支持的来源信息");

        if (_sources.TryGetValue(tInfo, out var source))
            return ValueTask.FromResult(source);

        source = Source.Create(SourceId.Create(), info);
        _sources[tInfo] = source;
        accessor.Add(source);

        return ValueTask.FromResult(source);
    }
}