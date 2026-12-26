using System.Text.Json.Serialization;
using ThabeSoft.Strack.Sources.XingZhe;
using ThabeSoft.Strack.Units;
using ThabeSoft.Strack.XingZhe.Converters;

namespace ThabeSoft.Strack.XingZhe.Models;


/// <summary>
/// 活动响应
/// </summary>
internal sealed record class ActivityData
{
    /// <summary>
    /// 详情
    /// </summary>
    [JsonPropertyName("workout")]
    public required InfoData Info { get; init; }

    /// <summary>
    /// 活动信息
    /// </summary>
    public sealed record class InfoData
    {
        /// <summary>
        /// 活动 Id
        /// </summary>
        [JsonPropertyName("id")]
        [JsonConverter(typeof(XingZheActivityIdConverter))]
        public required XingZheActivityId Id { get; init; }

        /// <summary>
        /// 标题
        /// </summary>
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        /// <summary>
        /// 活动类型
        /// </summary>
        [JsonPropertyName("sport")]
        public required XingZheActivityType Type { get; init; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [JsonPropertyName("start_time")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTimeOffset StartTime { get; init; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [JsonPropertyName("end_time")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTimeOffset EndTime { get; init; }

        /// <summary>
        /// 采样点数量
        /// </summary>
        [JsonPropertyName("point_counts")]
        public int SamplesCounts { get; init; }

        /// <summary>
        /// 持续时间
        /// </summary>
        [JsonPropertyName("duration")]
        [JsonConverter(typeof(SecondsConverter))]
        public required TimeSpan Duration { get; init; }

        /// <summary>
        /// 持续距离 
        /// </summary>
        [JsonPropertyName("distance")]
        [JsonConverter(typeof(MetersConverter))]
        public required Length Distance { get; init; }


        /// <summary> 用户 Id </summary>
        [JsonPropertyName("user")]
        [JsonConverter(typeof(XingZheUserIdConverter))]
        public XingZheUserId UserId { get; init; }
    }
}