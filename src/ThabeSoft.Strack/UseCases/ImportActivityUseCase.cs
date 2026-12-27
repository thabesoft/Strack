using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.Import.XingZhe;
using ThabeSoft.Strack.Repositories;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.UseCases;


internal sealed class ImportActivityUseCase(
        IImporterProvider importerProvider,
        IXingZheSourceRepository xingZheSourceRepository,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    ) : IImportActivityUseCase
{
    private readonly IImporter _importer = importerProvider.Get(Sources.SourceType.XingZhe);

    public async Task<ActivityId> FromXingZheAsync(
        XingZheActivityId xingZheActivityId,
        CancellationToken cancellationToken = default)
    {
        var query = XingZheImportQuery.FromActivityId(xingZheActivityId);
        var importResult = await _importer.ImportAsync(query, cancellationToken);

        // 获取来源
        if (importResult.Activity.Source is not ImportXingZheSource xingZhe)
            throw new InvalidOperationException($"未知的来源: {importResult.Activity.Source}");


        // 来源
        var source = await xingZheSourceRepository
            .GetOrCreate(xingZhe.UserId, xingZhe.ActivityId, cancellationToken);

        // 活动
        var activity = await activityRepository
            .GetOrCreateBySourceAsync(source.Id, cancellationToken);
        var importedActivity = importResult.Activity;
        activity = activity with
        {
            Title = importedActivity.Title,
            StartTime = importedActivity.StartTime,
            EndTime = importedActivity.EndTime,
            Type = importedActivity.Type
        };

        // 采样
        var samplesBuilder = ImmutableArray.CreateBuilder<Sample>();
        foreach (var importedSample in importResult.Samples)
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
}
