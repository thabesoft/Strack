using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Json.Converters;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动列表响应
/// </summary>
public sealed record class ActivitiesData
{
    [JsonPropertyName("data")]
    public ImmutableArray<ActivityItem> Items { get; init; } = [];


    public sealed record class ActivityItem
    {
        /// <summary> 活动 Id </summary>
        [JsonPropertyName("id")]
        [JsonConverter(typeof(ActivityIdConverter))]
        public required ActivityId Id { get; init; }

        /// <summary> 活动 Id </summary>
        [JsonPropertyName("uuid")]
        public required Guid Uuid { get; init; }

        /// <summary> 活动类型 </summary>
        [JsonPropertyName("sport")]
        public required ActivityType Type { get; init; }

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
        public required Length DistanceMeters { get; init; }

        /// <summary> 缩略图 </summary>
        [JsonPropertyName("thumbnail")]
        [JsonConverter(typeof(UrlToUriConverter))]
        public required Uri Thumbnail { get; init; }

        /// <summary> 行者热度 <a href="https://www.imxingzhe.com/document/298">官方解释</a> </summary>
        [JsonPropertyName("credits")]
        public required double Credits { get; init; }

        /// <summary> 开始时间 </summary>
        [JsonPropertyName("start_time")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public required DateTimeOffset StartTime { get; init; }

        /// <summary> 平均速度 </summary>
        [JsonPropertyName("avg_speed")]
        [JsonConverter(typeof(KilometersPerHourConverter))]
        public Speed AvgSpeed { get; init; }

        /// <summary> 总爬升 </summary>
        [JsonPropertyName("elevation_gain")]
        [JsonConverter(typeof(MetersConverter))]
        public Length ElevationGain { get; init; }

        /// <summary> 负荷 </summary>
        [JsonPropertyName("tss")]
        public double Tss { get; init; }

        /// <summary> 是否是合并活动 </summary>
        [JsonPropertyName("is_merge")]
        public bool IsMerge { get; init; }

        /// <summary> 是否有踏频数据 </summary>
        [JsonPropertyName("has_cadence")]
        public bool HasCadence { get; init; }

        /// <summary> 是否有心率数据 </summary>
        [JsonPropertyName("has_heartrate")]
        public bool HasHeartrate { get; init; }

        /// <summary> 是否有功率数据 </summary>
        [JsonPropertyName("has_power")]
        public bool HasPower { get; init; }

        /// <summary> 是否有路段 </summary>
        [JsonPropertyName("is_segment")]
        public bool IsSegment { get; init; }

        /// <summary> 途径城市 </summary>
        [JsonPropertyName("cities")]
        public ImmutableArray<CityItem> Cities { get; init; } = [];



        [JsonPropertyName("hidden")]
        internal int Hidden { get; init; }

        [JsonPropertyName("map_hidden")]
        internal int MapHidden { get; init; }

        /// <summary> 位置来源? </summary>
        [JsonPropertyName("loc_source")]
        internal int LocSource { get; init; }

        /// <summary> 活动详情? </summary>
        [JsonPropertyName("sport_detail")]
        internal int? ActivityDetail { get; init; }

        [JsonPropertyName("sport_editable")]
        internal bool SportEditable { get; init; }

        [JsonPropertyName("product")]
        internal int Product { get; init; }

        [JsonPropertyName("product_name")]
        internal string? ProductName { get; init; }

        [JsonPropertyName("manufacturer")]
        internal string? Manufacturer { get; init; }

        [JsonPropertyName("title_city_name")]
        internal string? TitleCityName { get; init; }

        [JsonPropertyName("slopes_overview")]
        internal JsonElement SlopesOverview { get; init; }


        public sealed record class CityItem
        {
            /// <summary> 国家 </summary>
            [JsonPropertyName("country")]
            public required string Country { get; init; }

            /// <summary> 身份 </summary>
            [JsonPropertyName("province")]
            public required string Province { get; init; }

            /// <summary> 城市 </summary>
            [JsonPropertyName("city")]
            public required string City { get; init; }
        }
    }
}