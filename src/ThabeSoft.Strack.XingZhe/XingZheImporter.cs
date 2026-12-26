using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.XingZhe.Models;

namespace ThabeSoft.Strack.XingZhe;


internal sealed class XingZheImporter(
        XingZheClient client,
        IXingZheSourceRepository xingZheSourceProvider,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    ) : IImporter
{
    public SourceType Source { get; } = SourceType.XingZhe;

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
        var xingzheUserId = XingZheUserId.From(activityResponse.Data.Info.UserId.Value);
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


    private static ImmutableArray<Sample> GetSamples(ActivityId activityId, ActivitySamplesData data)
    {
        var builder = ImmutableArray.CreateBuilder<Sample>();

        for (int index = 0; index < data.Timestamp.Length; index++)
        {
            var sample = new Sample()
            {
                Id = SampleId.Create(),
                ActivityId = activityId,
                Timestamp = data.Timestamp[index],


                Speed = ElementAtOrNull(data.Speed, index),
                Distance = ElementAtOrNull(data.Distance, index),
                Location = ElementAtOrNull(data.Location, index),
                Altitude = ElementAtOrNull(data.Altitude, index),

                // 传感器
                Temperature = ElementAtOrNull(data.Temperature, index),
                Heartrate = ElementAtOrNull(data.Heartrate, index),
                Cadence = ElementAtOrNull(data.Cadence, index),
                Power = ElementAtOrNull(data.Power, index)
            };

            builder.Add(sample);
        }

        return builder.ToImmutableArray();
    }

    private static T? ElementAtOrNull<T>(IReadOnlyList<T> values, int index)
    {
        if (values is null || (uint)index >= (uint)values.Count)
            return default;

        return values[index];
    }
}