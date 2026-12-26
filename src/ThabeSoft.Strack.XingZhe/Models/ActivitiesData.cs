using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Sources.XingZhe;
using ThabeSoft.Strack.Units;
using ThabeSoft.Strack.XingZhe.Converters;

namespace ThabeSoft.Strack.XingZhe.Models;


/// <summary>
/// 活动列表响应
/// </summary>
internal sealed record class ActivitiesData
{
    [JsonPropertyName("data")]
    public ImmutableArray<ItemData> Items { get; init; } = [];


    public sealed record class ItemData
    {
        /// <summary> 活动 Id </summary>
        [JsonPropertyName("id")]
        [JsonConverter(typeof(XingZheActivityIdConverter))]
        public required XingZheActivityId Id { get; init; }

        /// <summary> 活动类型 </summary>
        [JsonPropertyName("sport")]
        public required XingZheActivityType Type { get; init; }

        /// <summary> 活动标题 </summary>
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        /// <summary> 持续时间 </summary>
        [JsonPropertyName("duration")]
        [JsonConverter(typeof(SecondsConverter))]
        public required TimeSpan Duration { get; init; }

        /// <summary> 总距离 </summary>
        [JsonPropertyName("distance")]
        [JsonConverter(typeof(MetersConverter))]
        public required Length Distance { get; init; }

        /// <summary> 开始时间 </summary>
        [JsonPropertyName("start_time")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public required DateTimeOffset StartTime { get; init; }
    }
}