using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Contents.Queries;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Shared.Extensions;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.UseCases;


public interface IImportActivityUseCase
{
    Task<ActivityId> ImportAsync(Content content, CancellationToken cancellationToken = default);
    Task<ActivityId> ImportAsync(IContentQuery query, CancellationToken cancellationToken = default);
}


internal sealed class ImportActivityUseCase(
        IEnumerable<IContentQueryHandler> contentProviders,
        ISourceRepository sourceRepository,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    ) : IImportActivityUseCase
{
    public async Task<ActivityId> ImportAsync(
        Content content,
        CancellationToken cancellationToken = default)
    {
        // 来源
        var source = await sourceRepository
            .GetOrCreateAsync(content.Source.Info, cancellationToken);

        // 活动
        var activity = (await activityRepository
            .GetOrCreateBySourceAsync(source.Id, cancellationToken)) with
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
        IContentQuery query,
        CancellationToken cancellationToken = default)
    {
        var content = await contentProviders
            .FirstCanHandleAsync(query, cancellationToken);

        return await ImportAsync(content, cancellationToken);
    }
}