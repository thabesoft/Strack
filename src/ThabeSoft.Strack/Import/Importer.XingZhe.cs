using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Extensions;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.XingZhe;
using ThabeSoft.XingZheClient;
using ThabeSoft.XingZheClient.Activities;

namespace ThabeSoft.Strack.Import;


internal sealed class XingZheImporter(
        IXingZheClient client,
        IXingZheSourceRepository xingZheSourceProvider,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    ) : IImporter
{
    public SourceType Source { get; } = SourceType.XingZhe;

    public bool CanImport(IImportQuery query)
    {
        return query is XingZheImportQuery;
    }

    public async ValueTask<ImportResult> ImportAsync(
        IImportQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is not XingZheImportQuery xingZhe)
            throw new NotSupportedException($"不支持的查询参数: {query}");

        // 请求活动信息
        var activityResponse = await client.GetActivityAsync(ActivityQuery.From(xingZhe.ActivityId.Value), cancellationToken);
        if (!activityResponse.IsSuccess)
            throw new InvalidProgramException($"行者活动信息请求失败: {activityResponse.Message}");

        // 加载来源实体
        var xingzheUserId = XingZheUserId.From(activityResponse.Data.User.Id.Value);
        var xingzheActivityId = XingZheActivityId.From(activityResponse.Data.Info.Id.Value);
        var xingzheSource = await xingZheSourceProvider.GetAsync(xingzheUserId, xingzheActivityId, cancellationToken);

        // 加载活动实体
        var activity = await activityRepository.GetBySourceAsync(xingzheSource.Id, cancellationToken);
        // 更新实体信息
        var updateActivity = activity with
        {
            Title = activityResponse.Data.Info.Title,
            StartTime = activityResponse.Data.Info.StartTime,
            EndTime = activityResponse.Data.Info.EndTime
        };
        if (activity != updateActivity)
            await activityRepository.SaveAsync(updateActivity, cancellationToken);


        // 请求采样信息
        var samplesResponse = await client.GetActivitySamplesAsync(xingZhe.ActivityId.Value, cancellationToken);
        if (!samplesResponse.IsSuccess)
            throw new InvalidProgramException($"行者活动采样请求失败: {activityResponse.Message}");
        // 储存采样信息
        var samples = GetSamples(updateActivity.Id, samplesResponse.Data);
        await sampleRepository.SetRangeAsync(samples, cancellationToken);


        return new()
        {
            Activity = activity,
            Samples = samples
        };
    }


    private static ImmutableArray<Sample> GetSamples(Activities.ActivityId activityId, ActivitySamplesData data)
    {
        var builder = ImmutableArray.CreateBuilder<Sample>();

        for (int index = 0; index < data.Timestamp.Length; index++)
        {
            var sample = new Sample()
            {
                Id = SampleId.Create(),
                ActivityId = activityId,
                Timestamp = data.Timestamp[index],


                Speed = data.Speed.ElementAtOrNull(index),
                Distance = data.Distance.ElementAtOrNull(index),
                Location = data.Location.ElementAtOrNull(index),
                Altitude = data.Altitude.ElementAtOrNull(index),

                // 传感器
                Temperature = data.Temperature.ElementAtOrNull(index),
                Heartrate = data.Heartrate.ElementAtOrNull(index),
                Cadence = data.Cadence.ElementAtOrNull(index),
                Power = data.Power.ElementAtOrNull(index)
            };

            builder.Add(sample);
        }

        return builder.ToImmutableArray();
    }


}