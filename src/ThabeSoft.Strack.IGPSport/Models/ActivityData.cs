using System.Text.Json.Serialization;
using ThabeSoft.Strack.Shared.Json;
using ThabeSoft.Strack.Sources.IGPSport;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.IGPSport.Models;


/// <summary>
/// 活动响应
/// </summary>
internal sealed record class ActivityData
{
    /// <summary>
    /// Id
    /// </summary>
    [JsonPropertyName("rideId")]
    [JsonConverter(typeof(IGPSportActivityIdConverter))]
    public required IGPSportActivityId Id { get; init; }

    /// <summary>
    /// 用户Id Id
    /// </summary>
    [JsonPropertyName("memberId")]
    [JsonConverter(typeof(IGPSportUserIdConverter))]
    public required IGPSportUserId UserId { get; init; }

    /// <summary>
    /// 标题
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>
    /// 活动类型
    /// </summary>
    [JsonPropertyName("exerciseType")]
    public required IGPSportActivityType Type { get; init; }

    /// <summary>
    /// 开始时间
    /// </summary>
    [JsonPropertyName("startTime")]
    [JsonConverter(typeof(ActivityDataTimeJsonConverter))]
    public DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// 结束时间
    /// </summary>
    [JsonPropertyName("endTime")]
    [JsonConverter(typeof(ActivityDataTimeJsonConverter))]
    public DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// 持续时间
    /// </summary>
    [JsonPropertyName("movingTime")]
    [JsonConverter(typeof(SecondsConverter))]
    public required TimeSpan Duration { get; init; }

    /// <summary>
    /// 持续距离 
    /// </summary>
    [JsonPropertyName("rideDistance")]
    [JsonConverter(typeof(MetersConverter))]
    public required Length Distance { get; init; }

    /// <summary>
    /// Fit 文件网址
    /// </summary>
    [JsonPropertyName("fitUrl")]
    [JsonConverter(typeof(StringUrlJsonConverter))]
    public required Uri FitFileUrl { get; init; } 
}

/// <summary>
/// 活动开始时间解析  yyyy.MM.dd
/// </summary>
internal class ActivityDataTimeJsonConverter() :
    StringTimeJsonConverter("yyyy-MM-dd HH:mm:ss", TimeSpan.FromHours(8));