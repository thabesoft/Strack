using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Shared.Json;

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
    public required LapType Type { get; init; }

    /// <summary>
    /// 具体信息
    /// </summary>
    [JsonPropertyName("items")]
    public ImmutableArray<ItemData> Items { get; init; } = [];


    /// <summary>
    /// 记圈类型
    /// </summary>
    public enum LapType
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

    public sealed class ItemData
    {
        /// <summary>
        /// 活动 Id
        /// </summary>
        [JsonPropertyName("id")]
        [JsonConverter(typeof(IGPSportActivityIdConverter))]
        public required TimeSpan Id { get; init; }
    }
}

