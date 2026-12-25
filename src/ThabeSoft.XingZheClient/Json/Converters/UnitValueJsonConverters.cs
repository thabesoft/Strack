using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary>
/// Json 数值转换器
/// <c>(<see cref="double"/>|<see cref="long"/>|"3.14"|"1234)</c> → <typeparamref name="TValue"/>
/// </summary>
/// <typeparam name="TValue">单位类型</typeparam>
/// <param name="toUnit">转为带单位</param>
/// <param name="toValue">转为无单位</param>
internal abstract class NumberToValueJsonConverter<TValue>(
        Func<double, TValue> toUnit,
        Func<TValue, double> toValue
    ) : JsonConverter<TValue>
{
    public override TValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return toUnit(GetNumber(ref reader));
    }
    public override void Write(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(toValue(value));
    }
    private static double GetNumber(ref Utf8JsonReader reader)
    {
        if (reader.TryGetDouble(out var @double)) return @double;
        if (!reader.TryGetInt64(out var int64)) return int64;

        if (double.TryParse(reader.GetString(), out @double)) return @double;
        throw new JsonException("无效数值");
    }
}


/// <summary>
/// <c>3.5</c> m/s → <see cref="Speed"/> 
/// </summary>
internal sealed class MetersPerSecondConverter() : NumberToValueJsonConverter<Speed>
(
    Speed.FromMetersPerSecond,
    toValue: static unit => unit.MetersPerSecond
);
/// <summary>
/// <c>36.0</c> km/h → <see cref="Speed"/>
/// </summary>
internal sealed class KilometersPerHourConverter() : NumberToValueJsonConverter<Speed>
(
    Speed.FromKilometersPerHour,
    toValue: static unit => unit.KilometersPerHour
);


/// <summary>
/// <c>100.5</c> m → <see cref="Length"/>
/// </summary>
internal sealed class MetersConverter() : NumberToValueJsonConverter<Length>
(
    Length.FromMeters,
    toValue: static unit => unit.Meters
);

/// <summary>
/// <c>250</c> kcal → <see cref="Energy"/>
/// </summary>
internal sealed class CaloriesConverter() : NumberToValueJsonConverter<Energy>
(
    Energy.FromCalories,
    toValue: static unit => unit.Calories
);

/// <summary>
/// <c>85</c> bpm → <see cref="Frequency"/>
/// </summary>
internal sealed class BeatsPerMinuteConverter() : NumberToValueJsonConverter<Frequency>
(
    Frequency.FromBeatsPerMinute,
    toValue: static unit => unit.BeatsPerMinute
);

/// <summary>
/// <c>25.5</c> ℃ → <see cref="Temperature"/>
/// </summary>
internal sealed class CelsiusConverter() : NumberToValueJsonConverter<Temperature>
(
    Temperature.FromCelsius,
    toValue: static unit => unit.Celsius
);

/// <summary>
/// <c>220</c> W → <see cref="Power"/>
/// </summary>
internal sealed class WattsConverter() : NumberToValueJsonConverter<Power>
(
    Power.FromWatts,
    toValue: static unit => unit.Watts
);

/// <summary>
/// <c>0.55</c> % → <see cref="Percentage"/>
/// </summary>
internal sealed class PercentageConverter() : NumberToValueJsonConverter<Percentage>
(
    Percentage.FromValue,
    toValue: static unit => unit.Value
);

/// <summary>
/// <c>65.5</c> kg → <see cref="Mass"/>
/// </summary>
internal sealed class KilogramsConverter() : NumberToValueJsonConverter<Mass>
(
    Mass.FromKilograms,
    toValue: static unit => unit.Kilograms
);


/// <summary>
/// <c>3600</c> s → <see cref="TimeSpan"/>
/// </summary>
internal sealed class SecondsConverter() : NumberToValueJsonConverter<TimeSpan>
(
    TimeSpan.FromSeconds,
    toValue: static unit => unit.TotalSeconds
);

/// <summary>
/// <c>1798187941000</c> Unix ms → <see cref="DateTimeOffset"/>
/// </summary>
internal sealed class UnixMillisecondsConverter() : NumberToValueJsonConverter<DateTimeOffset>
(
    toUnit: static value => value.ToUnixTimeMilliseconds().ToDateTimeOffset(),
    toValue: static unit => unit.ToUnixTimeMilliseconds()
);

/// <summary>
/// <c>1798187941</c> Unix s → <see cref="DateTimeOffset"/>
/// </summary>
internal sealed class UnixSecondsConverter() : NumberToValueJsonConverter<DateTimeOffset>
(
    toUnit: static value => value.ToUnixTimeSeconds().ToDateTimeOffset(),
    toValue: static unit => unit.ToUnixTimeSeconds()
);