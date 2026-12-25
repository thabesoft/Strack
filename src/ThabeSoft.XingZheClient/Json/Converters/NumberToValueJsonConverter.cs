using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Primitives.Units;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Medals;
using ThabeSoft.XingZheClient.Routes;
using ThabeSoft.XingZheClient.Segments;
using ThabeSoft.XingZheClient.Users;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary>
/// Json 数值转换器
/// <c>(<see cref="double"/>|<see cref="long"/>|"3.14"|"1234)</c> → <typeparamref name="TValue"/>
/// </summary>
/// <typeparam name="TValue">单位类型</typeparam>
/// <param name="toValue">转为带单位</param>
/// <param name="toNumber">转为无单位</param>
internal class NumberToValueJsonConverter<TValue>(
        Func<double, TValue> toValue,
        Func<TValue, double> toNumber
    ) : JsonConverter<TValue>
{
    public override TValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return toValue(GetNumber(ref reader));
    }
    public override void Write(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(toNumber(value));
    }

    private static double GetNumber(ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                if (reader.TryGetDouble(out var @double)) return @double;
                break;
            case JsonTokenType.String when TryParseStringNumber(reader.GetString(), out var parsed):
                return parsed;
        }

        throw new JsonException($"无效数值: {reader.TokenType}");
    }

    private static bool TryParseStringNumber(string? numberString, out double result)
    {
        return double.TryParse(
            numberString,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out result);
    }
}


#region --单位--

/// <summary>
/// <c>3.5</c> m/s → <see cref="Speed"/> 
/// </summary>
internal sealed class MetersPerSecondConverter() : NumberToValueJsonConverter<Speed>
(
    Speed.FromMetersPerSecond,
    toNumber: static unit => unit.MetersPerSecond
);
/// <summary>
/// <c>3.5</c> m/h → <see cref="Speed"/> 
/// </summary>
internal sealed class MetersPerHourConverter() : NumberToValueJsonConverter<Speed>
(
    Speed.FromMetersPerHour,
    toNumber: static unit => unit.MetersPerHour
);
/// <summary>
/// <c>36.0</c> km/h → <see cref="Speed"/>
/// </summary>
internal sealed class KilometersPerHourConverter() : NumberToValueJsonConverter<Speed>
(
    Speed.FromKilometersPerHour,
    toNumber: static unit => unit.KilometersPerHour
);


/// <summary>
/// <c>10</c> % → <see cref="Grade"/>
/// </summary>
internal sealed class GradePercentageConverter() : NumberToValueJsonConverter<Grade>
(
    toValue: static value => Grade.From(Percentage.FromValue(value)),
    toNumber: static unit => unit.Percentage.Value
);


/// <summary>
/// <c>100.5</c> m → <see cref="Length"/>
/// </summary>
internal sealed class MetersConverter() : NumberToValueJsonConverter<Length>
(
    Length.FromMeters,
    toNumber: static unit => unit.Meters
);

/// <summary>
/// <c>250</c> kcal → <see cref="Energy"/>
/// </summary>
internal sealed class CaloriesConverter() : NumberToValueJsonConverter<Energy>
(
    Energy.FromCalories,
    toNumber: static unit => unit.Calories
);

/// <summary>
/// <c>85</c> bpm → <see cref="Frequency"/>
/// </summary>
internal sealed class BeatsPerMinuteConverter() : NumberToValueJsonConverter<Frequency>
(
    Frequency.FromBeatsPerMinute,
    toNumber: static unit => unit.BeatsPerMinute
);

/// <summary>
/// <c>25.5</c> ℃ → <see cref="Temperature"/>
/// </summary>
internal sealed class CelsiusConverter() : NumberToValueJsonConverter<Temperature>
(
    Temperature.FromCelsius,
    toNumber: static unit => unit.Celsius
);

/// <summary>
/// <c>220</c> W → <see cref="Power"/>
/// </summary>
internal sealed class WattsConverter() : NumberToValueJsonConverter<Power>
(
    Power.FromWatts,
    toNumber: static unit => unit.Watts
);

/// <summary>
/// <c>0.55</c> % → <see cref="Percentage"/>
/// </summary>
internal sealed class PercentageConverter() : NumberToValueJsonConverter<Percentage>
(
    Percentage.FromValue,
    toNumber: static unit => unit.Value
);

/// <summary>
/// <c>65.5</c> kg → <see cref="Mass"/>
/// </summary>
internal sealed class KilogramsConverter() : NumberToValueJsonConverter<Mass>
(
    Mass.FromKilograms,
    toNumber: static unit => unit.Kilograms
);


/// <summary>
/// <c>3600</c> s → <see cref="TimeSpan"/>
/// </summary>
internal sealed class SecondsConverter() : NumberToValueJsonConverter<TimeSpan>
(
    TimeSpan.FromSeconds,
    toNumber: static unit => unit.TotalSeconds
);

/// <summary>
/// <c>1798187941000</c> Unix ms → <see cref="DateTimeOffset"/>
/// </summary>
internal sealed class UnixMillisecondsConverter() : NumberToValueJsonConverter<DateTimeOffset>
(
    toValue: static value => value.ToUnixTimeMilliseconds().ToDateTimeOffset(),
    toNumber: static unit => unit.ToUnixTimeMilliseconds()
);

/// <summary>
/// <c>1798187941</c> Unix s → <see cref="DateTimeOffset"/>
/// </summary>
internal sealed class UnixSecondsConverter() : NumberToValueJsonConverter<DateTimeOffset>
(
    toValue: static value => value.ToUnixTimeSeconds().ToDateTimeOffset(),
    toNumber: static unit => unit.ToUnixTimeSeconds()
);

#endregion

#region --id--

/// <summary>
/// 用户 Id <c>123456</c> → <see cref="UserId"/>
/// </summary>
internal sealed class UserIdConverter() : NumberToValueJsonConverter<UserId>
(
    toValue: static number => UserId.From((long)number),
    toNumber: static id => id.Value
);

/// <summary>
/// 活动 Id <c>123456</c> → <see cref="ActivityId"/>
/// </summary>
internal sealed class ActivityIdConverter() : NumberToValueJsonConverter<ActivityId>
(
    toValue: static number => ActivityId.From((long)number),
    toNumber: static id => id.Value
);

/// <summary>
/// 路书 Id <c>123456</c> → <see cref="SegmentId"/>
/// </summary>
internal sealed class RouteIdConverter() : NumberToValueJsonConverter<RouteId>
(
    toValue: static number => (RouteId)(long)number,
    toNumber: static id => id
);

/// <summary>
/// 勋章 Id <c>123456</c> → <see cref="SegmentId"/>
/// </summary>
internal sealed class MedalIdConverter() : NumberToValueJsonConverter<MedalId>
(
    toValue: static number => (MedalId)(long)number,
    toNumber: static id => id
);

/// <summary>
/// 赛段 Id <c>123456</c> → <see cref="SegmentId"/>
/// </summary>
internal sealed class SegmentIdConverter() : NumberToValueJsonConverter<SegmentId>
(
    toValue: static number => (SegmentId)(long)number,
    toNumber: static id => id
);


#endregion