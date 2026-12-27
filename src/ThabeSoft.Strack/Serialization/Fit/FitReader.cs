using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.Serialization.Fit;

internal static class FitReader
{
    public record class Result(Activity Activity, ImmutableArray<Sample> Samples);

    public static Task<Result> ReadAsync(
        Stream source,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Read(source), cancellationToken);
    }

    public static Result Read(Stream stream)
    {
        var decode = new Dynastream.Fit.Decode();
        var broadcaster = new Dynastream.Fit.MesgBroadcaster();


        var samples = ImmutableArray.CreateBuilder<Sample>();
        Activity? activity = null;

        decode.MesgEvent += (sender, e) =>
        {
            if (e.mesg.Num == Dynastream.Fit.MesgNum.Record)
            {
                var record = new Dynastream.Fit.RecordMesg(e.mesg);
                samples.Add(record.ReadSample());
            }
            else if (e.mesg.Num == Dynastream.Fit.MesgNum.Session)
            {
                var session = new Dynastream.Fit.SessionMesg(e.mesg);
                activity = session.ReadActivity();
            }
        };

        decode.Read(stream);

        return new
        (
            activity ?? throw new InvalidOperationException("无法读取活动信息"),
            samples.ToImmutableArray()
        );
    }

    private static Activity ReadActivity(this Dynastream.Fit.SessionMesg session)
    {
        var startTime = session.GetStartTime().ToDateTimeOffset();
        var endTime = session.GetTimestamp().ToDateTimeOffset();
        var activityType = session.GetSport()?.ToActivityType() ?? ActivityType.Unknown;

        return Activity.CreateTemplate() with
        {
            StartTime = startTime,
            EndTime = endTime,
            Type = activityType,
        };
    }

    private static Sample ReadSample(this Dynastream.Fit.RecordMesg record)
    {
        // 时间
        var timestamp = record.GetTimestamp().ToDateTimeOffset();

        // 位置
        GeoCoordinate? location = null;
        var (latSemi, lonSemi) = (record.GetPositionLat(), record.GetPositionLong());
        if (latSemi.HasValue && lonSemi.HasValue)
        {
            var latDeg = latSemi.Value * (180.0 / (1 << 31));
            var lonDeg = lonSemi.Value * (180.0 / (1 << 31));
            location = GeoCoordinate.From(longitude: lonDeg, latitude: latDeg);
        }

        // 海拔
        var altitude = (record.GetEnhancedAltitude() ?? record.GetAltitude())?.ToMeters();

        // 速度 m/s
        var speed = (record.GetEnhancedSpeed() ?? record.GetSpeed())?.ToMph();

        // 距离
        var distance = record.GetDistance()?.ToMeters();

        // 心率
        var heartrate = record.GetHeartRate()?.ToBpm();

        // 踏频
        var cadence = record.GetCadence()?.ToBpm();

        // 功率
        var power = record.GetPower()?.ToWatts();

        // 温度
        var temperature = record.GetTemperature()?.ToCelsius();

        return Sample.CreateTemplate(timestamp) with
        {
            Location = location,
            Altitude = altitude,
            Speed = speed,
            Distance = distance,
            Heartrate = heartrate,
            Cadence = cadence,
            Power = power,
            Temperature = temperature
        };
    }
}
file static class UnitExtensions
{
    public static DateTimeOffset ToDateTimeOffset(this Dynastream.Fit.DateTime value) => new(value.GetDateTime());
    public static Frequency ToBpm(this byte value) => Frequency.FromBeatsPerMinute(value);
    public static Temperature ToCelsius(this sbyte value) => Temperature.FromCelsius(value);
    public static Power ToWatts(this ushort value) => Power.FromWatts(value);
    public static Length ToMeters(this float value) => Length.FromMeters(value);
    public static Speed ToMph(this float value) => Speed.FromMetersPerHour(value);

    public static ActivityType ToActivityType(this Dynastream.Fit.Sport sport) => sport switch
    {
        Dynastream.Fit.Sport.Cycling => ActivityType.Cycling,
        Dynastream.Fit.Sport.Running => ActivityType.Running,
        Dynastream.Fit.Sport.Walking => ActivityType.Walking,
        _ => ActivityType.Unknown
    };
}