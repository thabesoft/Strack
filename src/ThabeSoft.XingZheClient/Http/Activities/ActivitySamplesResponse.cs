using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Internals;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Http.Activities;


/// <summary>
/// 活动采样点响应
/// </summary>
public sealed record class ActivitySamplesResponse
{
    /// <summary> 时间戳 - 秒级 Unix 时间戳 </summary>
    [JsonPropertyName("timestamp")]
    public double[] Timestamp { get; init; } = [];

    /// <summary> 速度 - 千米时 </summary>
    [JsonPropertyName("speed")]
    public double[] Speed { get; init; } = [];

    /// <summary> 距离 - 米 </summary>
    [JsonPropertyName("distance")]
    public double[] Distance { get; init; } = [];


    #region --位置--

    /// <summary> 海拔 - 米 </summary>
    [JsonPropertyName("altitude")]
    public double[] Altitude { get; init; } = [];

    [JsonPropertyName("location")]
    public double[][] Location { get; init; } = [];

    #endregion
    
    #region --传感器--

    /// <summary> 踏频 - 次/分 </summary>
    [JsonPropertyName("cadence")]
    public double[] Cadence { get; init; } = [];

    /// <summary> 心率 - 次/分 </summary>
    [JsonPropertyName("heartrate")]
    public double[] Heartrate { get; init; } = [];

    /// <summary> 温度 - 摄氏度</summary>
    [JsonPropertyName("temperature")]
    public double[] Temperature { get; init; } = [];

    #endregion

    #region --功率--

    /// <summary> 功率 - 瓦 </summary>
    [JsonPropertyName("power")]
    public double[] Power { get; init; } = [];


    /// <summary> 右平衡 - 百分比 </summary>
    [JsonPropertyName("right_balance")]
    public double[] RightBalance { get; init; } = [];

    /// <summary> 右脚踏平滑度 - 百分比 </summary>
    [JsonPropertyName("right_pedal_smoothness")]
    public double[] RightPedalSmoothness { get; init; } = [];

    /// <summary> 右脚踏扭矩有效性 - 百分比 </summary>
    [JsonPropertyName("right_torque_effectiveness")]
    public double[] RightTorqueEffectiveness { get; init; } = [];



    /// <summary> 左平衡 - 百分比 </summary>
    [JsonPropertyName("left_balance")]
    public double[] LeftBalance { get; init; } = [];

    /// <summary> 左脚踏平滑度 - 百分比 </summary>
    [JsonPropertyName("left_pedal_smoothness")]
    public double[] LeftPedalSmoothness { get; init; } = [];

    /// <summary> 左脚踏扭矩有效性 - 百分比 </summary>
    [JsonPropertyName("left_torque_effectiveness")]
    public double[] LeftTorqueEffectiveness { get; init; } = [];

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
            Timestamp = Timestamp[index]
                    .ToUnixTime()
                    .ToDateTimeOffset(TimeSpan.FromHours(8)),
            Speed = Speed.ElementAtOrNull(index)
                    ?.ToMetersPerSecond(),
            Distance = Distance.ElementAtOrNull(index)
                    ?.ToMeters(),
            Position = PositionAtOrNull(index),

            // 传感器
            Temperature = Temperature.ElementAtOrNull(index)
                    ?.ToCelsius(),
            Heartrate = Heartrate.ElementAtOrNull(index)
                    ?.ToPerMinute(),
            Cadence = Cadence.ElementAtOrNull(index)
                    ?.ToPerMinute(),

            // 功率
            Power = Power.ElementAtOrNull(index)
                    ?.ToWatts(),
            RightBalance = RightBalance.ElementAtOrNull(index)
                    ?.ToPercentage(),
            RightPedalSmoothness = RightPedalSmoothness.ElementAtOrNull(index)
                    ?.ToPercentage(),
            RightTorqueEffectiveness = RightTorqueEffectiveness.ElementAtOrNull(index)
                    ?.ToPercentage(),
            LeftBalance = LeftBalance.ElementAtOrNull(index)
                    ?.ToPercentage(),
            LeftPedalSmoothness = LeftPedalSmoothness.ElementAtOrNull(index)
                    ?.ToPercentage(),
            LeftTorqueEffectiveness = LeftTorqueEffectiveness.ElementAtOrNull(index)
                    ?.ToPercentage(),
        };
    }
    private GeoPosition? PositionAtOrNull(int index)
    {
        var location = Location.ElementAtOrDefault(index);
        if (location is null) return default;

        var (lng, lat) = (location[0], location[1]);
        var geoPoint = new GeoPoint(Latitude: lat, Longitude: lng);
        var altitude = Altitude.ElementAtOrNull(index)?.ToMeters();

        return new GeoPosition(geoPoint, altitude);
    }
}