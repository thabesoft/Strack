using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.Infos;

namespace ThabeSoft.Strack.UseCases;




public sealed class ImportActivityUseCase(
        IEnumerable<IContentProvider> contentProviders,
        ISourceRepository sourceRepository,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    )
{
    public async Task<ActivityId> ImportAsync(
        Content content,
        CancellationToken cancellationToken = default)
    {
        // 来源
        var source = await GetOrCreateSourceByInfoAsync(content.Source.Info, cancellationToken);

        // 活动
        var activity = await activityRepository
            .GetOrCreateBySourceAsync(source.Id, cancellationToken);
        activity = activity with
        {
            Title = content.Activity.Title,
            StartTime = content.Activity.StartTime,
            EndTime = content.Activity.EndTime,
            Type = content.Activity.Type
        };

        // 采样
        var samplesBuilder = ImmutableArray.CreateBuilder<Sample>();
        foreach (var importedSample in content.Samples)
        {
            var sample = await sampleRepository.GetOrCreateAsync(activity.Id, importedSample.Timestamp, cancellationToken);
            samplesBuilder.Add(sample with
            {
                Location = importedSample.Location,
                Altitude = importedSample.Altitude,
                Temperature = importedSample.Temperature,

                Speed = importedSample.Speed,
                Distance = importedSample.Distance,
                Heartrate = importedSample.Heartrate,
                Cadence = importedSample.Cadence,
                Power = importedSample.Power
            });
        }
        var samples = samplesBuilder.ToImmutableArray();

        // 储存
        await activityRepository.SaveAsync(activity, cancellationToken);
        await sampleRepository.SetRangeAsync(samples, cancellationToken);


        return activity.Id;

    }

    public async Task<ActivityId> ImportAsync(
        IQuery query,
        CancellationToken cancellationToken = default)
    {
        var provider = contentProviders
            .FirstOrDefault(x => x.CanHandle(query))
            ?? throw new InvalidOperationException($"无法获取内容: {query}");

        var content = await provider.GetAsync(query, cancellationToken);

        return await ImportAsync(content, cancellationToken);
    }


    private async Task<Source> GetOrCreateSourceByInfoAsync(
        SourceInfo info,
        CancellationToken cancellationToken = default)
    {
        return info switch
        {
            XingZheSourceInfo xingzhe => await sourceRepository
                .GetOrCreateAsync(xingzhe, cancellationToken),

            _ => throw new NotSupportedException("不支持的来源: {}")
        };
    }
}