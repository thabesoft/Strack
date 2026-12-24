using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThabeSoft.XingZheClient.Http.Activities;


/// <summary>
/// 活动列表响应
/// </summary>
public readonly record struct ActivitiesResponse
{
    [JsonPropertyName("data")]
    public required ActivityDto[] Activities { get; init; }


    public readonly record struct ActivityDto
    {
        [JsonPropertyName("id")]
        public required long Id { get; init; }

        [JsonPropertyName("uuid")]
        public required string Uuid { get; init; }

        [JsonPropertyName("sport")]
        public required int Sport { get; init; }

        [JsonPropertyName("sport_detail")]
        public int? SportDetail { get; init; }

        [JsonPropertyName("sport_editable")]
        public bool SportEditable { get; init; }

        [JsonPropertyName("title")]
        public required string Title { get; init; }

        [JsonPropertyName("duration")]
        public required int DurationSeconds { get; init; }

        [JsonPropertyName("distance")]
        public required double DistanceMeters { get; init; }

        [JsonPropertyName("elevation_gain")]
        public double ElevationGainMeters { get; init; }

        [JsonPropertyName("start_time")]
        public required long StartTimeMs { get; init; }

        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; init; }

        [JsonPropertyName("tss")]
        public double? Tss { get; init; }

        [JsonPropertyName("loc_source")]
        public int LocSource { get; init; }

        [JsonPropertyName("has_cadence")]
        public bool HasCadence { get; init; }

        [JsonPropertyName("has_heartrate")]
        public bool HasHeartrate { get; init; }

        [JsonPropertyName("has_power")]
        public bool HasPower { get; init; }

        [JsonPropertyName("credits")]
        public double? Credits { get; init; }

        [JsonPropertyName("avg_speed")]
        public double AvgSpeed { get; init; }

        [JsonPropertyName("hidden")]
        public int Hidden { get; init; }

        [JsonPropertyName("map_hidden")]
        public int MapHidden { get; init; }

        [JsonPropertyName("is_merge")]
        public bool IsMerge { get; init; }

        [JsonPropertyName("product")]
        public int Product { get; init; }

        [JsonPropertyName("product_name")]
        public string? ProductName { get; init; }

        [JsonPropertyName("manufacturer")]
        public string? Manufacturer { get; init; }

        [JsonPropertyName("title_city_name")]
        public string? TitleCityName { get; init; }

        [JsonPropertyName("cities")]
        public IReadOnlyList<CityDto>? Cities { get; init; }

        [JsonPropertyName("is_segment")]
        public bool IsSegment { get; init; }

        [JsonPropertyName("slopes_overview")]
        public JsonElement SlopesOverview { get; init; }


        public readonly record struct CityDto
        {
            [JsonPropertyName("country")]
            public string? Country { get; init; }

            [JsonPropertyName("province")]
            public string? Province { get; init; }

            [JsonPropertyName("city")]
            public string? City { get; init; }
        }
    }
}