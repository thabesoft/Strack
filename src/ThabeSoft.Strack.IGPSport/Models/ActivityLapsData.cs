using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Shared.Json;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.IGPSport.Models;


internal sealed class ActivityLapData
{
    /// <summary>
    /// 活动 Id
    /// </summary>
    [JsonPropertyName("lapName")]
    public required string Name { get; init; }

    /// <summary>
    /// 记圈类型
    /// </summary>
    [JsonPropertyName("lapType")]
    public required ActivityLapType Type { get; init; }

    /// <summary>
    /// 具体信息
    /// </summary>
    [JsonPropertyName("items")]
    public ImmutableArray<ActivityLapDataItem> Items { get; init; } = [];
}

/// <summary>
/// 记圈类型
/// </summary>
public enum ActivityLapType
{
    /// <summary>
    /// 全段
    /// </summary>
    All,

    /// <summary>
    /// 常规
    /// </summary>
    Normal,
}

public sealed class ActivityLapDataItem
{
    /// <summary>
    /// 持续距离
    /// </summary>
    [JsonPropertyName("distance")]
    [JsonConverter(typeof(MetersConverter))]
    public required Length Distance { get; init; }

    /// <summary>
    /// 持续时间
    /// </summary>
    [JsonPropertyName("totalTimerTime")]
    [JsonConverter(typeof(SecondsConverter))]
    public required TimeSpan Duration { get; init; }
}