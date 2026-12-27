using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Shared.Json;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.IGPSport.Models;


/// <summary>
/// 活动列表响应
/// </summary>
internal sealed record class ActivitiesData
{
    [JsonPropertyName("pageNo")]
    public required int Page { get; init; }

    [JsonPropertyName("pageSize")]
    public required int PageSize { get; init; }

    [JsonPropertyName("totalPage")]
    public required int TotalPage { get; init; }

    [JsonPropertyName("rows")]
    public ImmutableArray<ItemData> Items { get; init; } = [];


    public sealed record class ItemData
    {
        /// <summary>
        /// 活动 Id
        /// </summary>
        [JsonPropertyName("rideId")]
        [JsonConverter(typeof(IGPSportActivityIdConverter))]
        public required IGPSportActivityId Id { get; init; }

        /// <summary>
        /// 活动类型
        /// </summary>
        [JsonPropertyName("exerciseType")]
        public required IGPSportActivityType Type { get; init; }

        /// <summary>
        /// 活动标题
        /// </summary>
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        /// <summary> 持续时间 </summary>
        [JsonPropertyName("totalMovingTime")]
        [JsonConverter(typeof(SecondsConverter))]
        public required TimeSpan Duration { get; init; }

        /// <summary>
        /// 骑行距离
        /// </summary>
        [JsonPropertyName("rideDistance")]
        [JsonConverter(typeof(MetersConverter))]
        public required Length Distance { get; init; }

        /// <summary> 开始时间 </summary>
        [JsonPropertyName("startTime")]
        [JsonConverter(typeof(TimeJsonConverter))]
        public required DateTimeOffset StartTime { get; init; }


        /// <summary>
        /// 活动开始时间解析  yyyy.MM.dd
        /// </summary>
        internal class TimeJsonConverter() :
            StringTimeJsonConverter("yyyy.MM.dd", TimeSpan.FromHours(8));
    }
}