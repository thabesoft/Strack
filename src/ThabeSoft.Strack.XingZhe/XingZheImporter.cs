using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.Import.XingZhe;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.XingZhe.Models;

namespace ThabeSoft.Strack.XingZhe;


internal sealed class XingZheImporter(XingZheClient client) : IImporter
{
    public SourceType Source { get; } = SourceType.XingZhe;

    public async Task<ImportResult> ImportAsync(
        IImportQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is not XingZheImportQuery xingZhe)
            throw new NotSupportedException($"不支持的查询参数: {query}");

        // 请求活动信息
        var activityResponse = await client.GetActivityAsync(ActivityQuery.From(xingZhe.ActivityId.Value), cancellationToken);
        if (!activityResponse.IsSuccess)
            throw new InvalidProgramException($"行者活动信息请求失败: {activityResponse.Message}");

        // 请求采样信息
        var samplesResponse = await client.GetActivitySamplesAsync(xingZhe.ActivityId.Value, cancellationToken);
        if (!samplesResponse.IsSuccess)
            throw new InvalidProgramException($"行者活动采样请求失败: {activityResponse.Message}");


        // 数据转换
        var activity = ToImportedActivity(activityResponse.Data);
        var samples = ToImportedSample(samplesResponse.Data);

        return new()
        {
            Activity = activity,
            Samples = samples
        };
    }


    private static ImportedActivity ToImportedActivity(ActivityData data)
    {
        return new()
        {
            Source = new ImportXingZheSource()
            {
                ActivityId = data.Info.Id,
                UserId = data.Info.UserId
            },
            Title = data.Info.Title,
            StartTime = data.Info.StartTime,
            EndTime = data.Info.EndTime,
            Type = data.Info.Type switch
            {
                XingZheActivityType.Running => ActivityType.Running,
                XingZheActivityType.Cycling => ActivityType.Biking,
                _ => ActivityType.Unknown
            }
        };
    }
    private static ImmutableArray<ImportedSample> ToImportedSample(ActivitySamplesData data)
    {
        var builder = ImmutableArray.CreateBuilder<ImportedSample>();

        for (int index = 0; index < data.Timestamp.Length; index++)
        {
            var sample = new ImportedSample()
            {
                Timestamp = data.Timestamp[index],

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