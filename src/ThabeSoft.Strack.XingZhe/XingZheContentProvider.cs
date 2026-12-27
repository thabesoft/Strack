using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Contents.Queries;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.XingZhe;
using ThabeSoft.Strack.XingZhe.Models;

namespace ThabeSoft.Strack.XingZhe;


internal sealed class XingZheContentProvider(
        XingZheClient client
    ) : IContentQueryHandler
{
    public bool CanHandle(IContentQuery location)
    {
        return location is XingZheQuery;
    }

    public async Task<Content> HandleAsync(
        IContentQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is not XingZheQuery xingZhe)
            throw new NotSupportedException($"不支持的查询参数: {query}");

        // 请求活动信息
        var activityResponse = await client.GetActivityAsync(ActivityQuery.Create(xingZhe.ActivityId.Value), cancellationToken);
        if (!activityResponse.IsSuccess)
            throw new InvalidProgramException($"行者活动信息请求失败: {activityResponse.Message}");

        // 请求采样信息
        var samplesResponse = await client.GetActivitySamplesAsync(xingZhe.ActivityId.Value, cancellationToken);
        if (!samplesResponse.IsSuccess)
            throw new InvalidProgramException($"行者活动采样请求失败: {activityResponse.Message}");


        // 数据转换
        var source = ToSource(activityResponse.Data.Info);
        var activity = ToActivity(activityResponse.Data);
        var samples = ToSample(samplesResponse.Data);

        return new()
        {
            Source = source,
            Activity = activity,
            Samples = samples
        };
    }

    private static Source ToSource(ActivityData.InfoData info)
    {
        var sourceInfo = new XingZheSourceInfo()
        {
            ActivityId = info.Id,
            UserId = info.UserId
        };

        return Source.CreateTemplate(sourceInfo);
    }

    private static Activity ToActivity(ActivityData data)
    {
        return Activity.CreateTemplate() with
        {
            Title = data.Info.Title,
            StartTime = data.Info.StartTime,
            EndTime = data.Info.EndTime,
            Type = data.Info.Type switch
            {
                XingZheActivityType.Running => ActivityType.Running,
                XingZheActivityType.Cycling => ActivityType.Cycling,
                _ => ActivityType.Unknown
            }
        };
    }
    private static ImmutableArray<Sample> ToSample(ActivitySamplesData data)
    {
        var builder = ImmutableArray.CreateBuilder<Sample>();

        for (int index = 0; index < data.Timestamp.Length; index++)
        {
            var sample = Sample.CreateTemplate(data.Timestamp[index]) with
            {
                // 属性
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


        static T? ElementAtOrNull<T>(IReadOnlyList<T> values, int index)
        {
            if (values is null || (uint)index >= (uint)values.Count)
                return default;

            return values[index];
        }
    }
}