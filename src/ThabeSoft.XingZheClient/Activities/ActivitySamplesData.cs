using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Primitives.Json.Converters;
using ThabeSoft.Strack.Primitives.Units;
using ThabeSoft.XingZheClient.Json.Converters;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动采样点响应
/// </summary>
public sealed record class ActivitySamplesData
{
    /// <summary>
    /// 时间戳
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonConverter(typeof(UnixSecondsArrayConverter))]
    public ImmutableArray<DateTimeOffset> Timestamp { get; init; } = [];

    /// <summary>
    /// 速度
    /// </summary>
    [JsonPropertyName("speed")]
    [JsonConverter(typeof(KilometersPerHourArrayConverter))]
    public ImmutableArray<Speed> Speed { get; init; } = [];

    /// <summary>
    /// 距离
    /// </summary>
    [JsonPropertyName("distance")]
    [JsonConverter(typeof(MetersArrayConverter))]
    public ImmutableArray<Length> Distance { get; init; } = [];


    /// <summary>
    /// 海拔
    /// </summary>
    [JsonPropertyName("altitude")]
    [JsonConverter(typeof(MetersArrayConverter))]
    public ImmutableArray<Length> Altitude { get; init; } = [];

    /// <summary>
    /// 坐标
    /// </summary>
    [JsonPropertyName("location")]
    [JsonConverter(typeof(GeoCoordinateLongitudeFirstArrayConverter))]
    public ImmutableArray<GeoCoordinate> Location { get; init; } = [];



    /// <summary>
    /// 踏频
    /// </summary>
    [JsonPropertyName("cadence")]
    [JsonConverter(typeof(BeatsPerMinuteArrayConverter))]
    public ImmutableArray<Frequency> Cadence { get; init; } = [];

    /// <summary>
    /// 心率
    /// </summary>
    [JsonPropertyName("heartrate")]
    [JsonConverter(typeof(BeatsPerMinuteArrayConverter))]
    public ImmutableArray<Frequency> Heartrate { get; init; } = [];

    /// <summary>
    /// 温度
    /// </summary>
    [JsonPropertyName("temperature")]
    [JsonConverter(typeof(CelsiusArrayConverter))]
    public ImmutableArray<Temperature> Temperature { get; init; } = [];



    /// <summary>
    /// 功率
    [JsonPropertyName("power")]
    [JsonConverter(typeof(WattsArrayConverter))]
    public ImmutableArray<Power> Power { get; init; } = [];

    /// <summary>
    /// 右平衡
    /// </summary>
    [JsonPropertyName("right_balance")]
    [JsonConverter(typeof(PercentageArrayConverter))]
    public ImmutableArray<Percentage> RightBalance { get; init; } = [];

    /// <summary>
    /// 右脚踏平滑度
    /// </summary>
    [JsonPropertyName("right_pedal_smoothness")]
    [JsonConverter(typeof(PercentageArrayConverter))]
    public ImmutableArray<Percentage> RightPedalSmoothness { get; init; } = [];

    /// <summary>
    /// 右脚踏扭矩有效性
    /// </summary>
    [JsonPropertyName("right_torque_effectiveness")]
    [JsonConverter(typeof(PercentageArrayConverter))]
    public ImmutableArray<Percentage> RightTorqueEffectiveness { get; init; } = [];

    /// <summary>
    /// 左平衡
    /// </summary>
    [JsonPropertyName("left_balance")]
    [JsonConverter(typeof(PercentageArrayConverter))]
    public ImmutableArray<Percentage> LeftBalance { get; init; } = [];

    /// <summary>
    /// 左脚踏平滑度
    /// </summary>
    [JsonPropertyName("left_pedal_smoothness")]
    [JsonConverter(typeof(PercentageArrayConverter))]
    public ImmutableArray<Percentage> LeftPedalSmoothness { get; init; } = [];

    /// <summary>
    /// 左脚踏扭矩有效性
    /// </summary>
    [JsonPropertyName("left_torque_effectiveness")]
    [JsonConverter(typeof(PercentageArrayConverter))]
    public ImmutableArray<Percentage> LeftTorqueEffectiveness { get; init; } = [];
}