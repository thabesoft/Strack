using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Internals;
using ThabeSoft.XingZheClient.Json.Converters;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动采样点响应
/// </summary>
public sealed record class ActivitySamplesData
{
    /// <summary> 时间戳 - 秒级 Unix 时间戳 </summary>
    [JsonPropertyName("timestamp")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<UnixSecondsToDateTimeOffsetJsonConverter, DateTimeOffset>))]
    public ImmutableArray<DateTimeOffset> Timestamp { get; init; } = [];

    /// <summary> 速度 - 千米时 </summary>
    [JsonPropertyName("speed")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<KilometersPerHourToSpeedJsonConverter, Speed>))]
    public ImmutableArray<Speed> Speed { get; init; } = [];

    /// <summary> 距离 - 米 </summary>
    [JsonPropertyName("distance")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<MetersToLengthJsonConverter, Length>))]
    public ImmutableArray<Length> Distance { get; init; } = [];


    #region --位置--

    /// <summary> 海拔 - 米 </summary>
    [JsonPropertyName("altitude")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<MetersToLengthJsonConverter, Length>))]
    public ImmutableArray<Length> Altitude { get; init; } = [];

    /// <summary> 海拔 - 米 </summary>
    [JsonPropertyName("location")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<GeoPointLongitudeFirstJsonConverter, GeoPoint>))]
    public ImmutableArray<GeoPoint> Location { get; init; } = [];

    #endregion

    #region --传感器--

    /// <summary> 踏频 - 次/分 </summary>
    [JsonPropertyName("cadence")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<BeatsPerMinuteToFrequencyJsonConverter, Frequency>))]
    public ImmutableArray<Frequency> Cadence { get; init; } = [];

    /// <summary> 心率 - 次/分 </summary>
    [JsonPropertyName("heartrate")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<BeatsPerMinuteToFrequencyJsonConverter, Frequency>))]
    public ImmutableArray<Frequency> Heartrate { get; init; } = [];

    /// <summary> 温度 - 摄氏度</summary>
    [JsonPropertyName("temperature")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<CelsiusToTemperatureJsonConverter, Temperature>))]
    public ImmutableArray<Temperature> Temperature { get; init; } = [];

    #endregion

    #region --功率--

    /// <summary> 功率 - 瓦 </summary>
    [JsonPropertyName("power")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<WattsToPowerJsonConverter, Power>))]
    public ImmutableArray<Power> Power { get; init; } = [];


    /// <summary> 右平衡 - 百分比 </summary>
    [JsonPropertyName("right_balance")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<PercentageJsonConverter, Percentage>))]
    public ImmutableArray<Percentage> RightBalance { get; init; } = [];

    /// <summary> 右脚踏平滑度 - 百分比 </summary>
    [JsonPropertyName("right_pedal_smoothness")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<PercentageJsonConverter, Percentage>))]
    public ImmutableArray<Percentage> RightPedalSmoothness { get; init; } = [];

    /// <summary> 右脚踏扭矩有效性 - 百分比 </summary>
    [JsonPropertyName("right_torque_effectiveness")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<PercentageJsonConverter, Percentage>))]
    public ImmutableArray<Percentage> RightTorqueEffectiveness { get; init; } = [];



    /// <summary> 左平衡 - 百分比 </summary>
    [JsonPropertyName("left_balance")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<PercentageJsonConverter, Percentage>))]
    public ImmutableArray<Percentage> LeftBalance { get; init; } = [];

    /// <summary> 左脚踏平滑度 - 百分比 </summary>
    [JsonPropertyName("left_pedal_smoothness")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<PercentageJsonConverter, Percentage>))]
    public ImmutableArray<Percentage> LeftPedalSmoothness { get; init; } = [];

    /// <summary> 左脚踏扭矩有效性 - 百分比 </summary>
    [JsonPropertyName("left_torque_effectiveness")]
    [JsonConverter(typeof(ArrayToImmutableArrayJsonConverter<PercentageJsonConverter, Percentage>))]
    public ImmutableArray<Percentage> LeftTorqueEffectiveness { get; init; } = [];

    #endregion




    public ActivitySampleCollection ToActivitySampleCollection()
    {
        var samples = new ActivitySample[Timestamp.Length];

        Length maxDistanceStatistics = default;
        // 速度
        Statistics<Speed> speedStatistics = default;
        Statistics<Speed> activeSpeedStatistics = default;
        // 踏频
        Statistics<Frequency> cadenceStatistics = default;
        Statistics<Frequency> activeCadenceStatistics = default;
        // 心率
        Statistics<Frequency> heartrateStatistics = default;
        Statistics<Frequency> activeHeartrateStatistics = default;
        // 功率
        Statistics<Power> powerStatistics = default;
        Statistics<Power> activePowerStatistics = default;


        for (int index = 0; index < samples.Length; index++)
        {
            var sample = samples[index] = ActivitySampleAt(index);

            // 总数据
            speedStatistics = speedStatistics.WithOptionalValue(sample.Speed);
            maxDistanceStatistics = maxDistanceStatistics > sample.Distance ? maxDistanceStatistics : sample.Distance ?? Length.Zero;
            cadenceStatistics = cadenceStatistics.WithOptionalValue(sample.Cadence);
            heartrateStatistics = heartrateStatistics.WithOptionalValue(sample.Heartrate);
            powerStatistics = powerStatistics.WithOptionalValue(sample.Power);

            // 如果缺失速度或者速度<=0则认为是暂停了
            if (sample.Speed is not { } speed || speed <= Primitives.Speed.Zero) continue;

            // 活动数据
            activeCadenceStatistics = activeCadenceStatistics.WithOptionalValue(sample.Cadence);
            activeHeartrateStatistics = activeHeartrateStatistics.WithOptionalValue(sample.Heartrate);
            activePowerStatistics = activePowerStatistics.WithOptionalValue(sample.Power);
        }

        return new()
        {
            Samples = [.. samples],
            Statistics = new()
            {
                TotalDistance = maxDistanceStatistics,

                Speed = speedStatistics,
                ActiveSpeed = activeSpeedStatistics,

                Cadence = cadenceStatistics,
                ActiveCadence = activeCadenceStatistics,

                Heartrate = heartrateStatistics,
                ActiveHeartrate = activeHeartrateStatistics,

                Power = powerStatistics,
                ActivePower = activePowerStatistics
            }
        };
    }
    private ActivitySample ActivitySampleAt(int index)
    {
        return new ActivitySample()
        {
            Timestamp = Timestamp[index],
            Speed = Speed.ElementAtOrNull(index),
            Distance = Distance.ElementAtOrNull(index),
            Position = PositionAtOrNull(index),

            // 传感器
            Temperature = Temperature.ElementAtOrNull(index),
            Heartrate = Heartrate.ElementAtOrNull(index),
            Cadence = Cadence.ElementAtOrNull(index),

            // 功率
            Power = Power.ElementAtOrNull(index),
            RightBalance = RightBalance.ElementAtOrNull(index),
            RightPedalSmoothness = RightPedalSmoothness.ElementAtOrNull(index),
            RightTorqueEffectiveness = RightTorqueEffectiveness.ElementAtOrNull(index),
            LeftBalance = LeftBalance.ElementAtOrNull(index),
            LeftPedalSmoothness = LeftPedalSmoothness.ElementAtOrNull(index),
            LeftTorqueEffectiveness = LeftTorqueEffectiveness.ElementAtOrNull(index)
        };
    }
    private GeoPosition? PositionAtOrNull(int index)
    {
        var geoPoint = Location.ElementAtOrNull(index);
        if (geoPoint is null) return null;

        var altitude = Altitude.ElementAtOrNull(index);
        return new GeoPosition(geoPoint.Value, altitude);
    }
}