using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary>
/// 带单位的值转换器
/// </summary>
/// <typeparam name="TUnit">单位类型</typeparam>
/// <param name="toUnit">转为带单位</param>
/// <param name="toDouble">转为无单位</param>
internal abstract class UnitValueJsonConverter<TUnit>(
        Func<double, TUnit> toUnit,
        Func<TUnit, double> toDouble
    ) : JsonConverter<TUnit>
{
    public override TUnit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return toUnit(GetValue(ref reader));

        static double GetValue(ref Utf8JsonReader reader)
        {
            if (reader.TryGetDouble(out var @double)) return @double;
            if (!reader.TryGetInt64(out var int64)) return int64;

            if (double.TryParse(reader.GetString(), out @double)) return @double;
            throw new JsonException("无效数值");
        }
    }

    public override void Write(Utf8JsonWriter writer, TUnit value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(toDouble(value));
    }
}


/// <summary> m/s -> Speed </summary>
internal sealed class MetersPerSecondToSpeedJsonConverter() : UnitValueJsonConverter<Speed>
(
    Speed.FromMetersPerSecond,
    u => u.MetersPerSecond
);

/// <summary> km/h -> Speed </summary>
internal sealed class KilometersPerHourToSpeedJsonConverter() : UnitValueJsonConverter<Speed>
(
    Speed.FromKilometersPerHour,
    u => u.KilometersPerHour
);


/// <summary> m -> Length </summary>
internal sealed class MetersToLengthJsonConverter() : UnitValueJsonConverter<Length>
(
    Length.FromMeters,
    u => u.Meters
);

/// <summary> bpm -> Frequency </summary>
internal sealed class BeatsPerMinuteToFrequencyJsonConverter() : UnitValueJsonConverter<Frequency>
(
    Frequency.FromBeatsPerMinute,
    u => u.BeatsPerMinute
);

/// <summary> ℃ -> Temperature </summary>
internal sealed class CelsiusToTemperatureJsonConverter() : UnitValueJsonConverter<Temperature>
(
    Temperature.FromCelsius,
    u => u.Celsius
);

/// <summary> w -> Power </summary>
internal sealed class WattsToPowerJsonConverter() : UnitValueJsonConverter<Power>
(
    Power.FromWatts,
    u => u.Watts
);

/// <summary> % -> Percentage </summary>
internal sealed class PercentageJsonConverter() : UnitValueJsonConverter<Percentage>
(
    Percentage.FromValue,
    u => u.Value
);

/// <summary> kg -> Mass </summary>
internal sealed class KilogramsToMassJsonConverter() : UnitValueJsonConverter<Mass>
(
    Mass.FromKilograms,
    u => u.Kilograms
);



/// <summary> s -> TimeSpan </summary>
internal sealed class SecondToTimeSpanJsonConverter() : UnitValueJsonConverter<TimeSpan>
(
    TimeSpan.FromSeconds,
    u => u.TotalSeconds
);

/// <summary> Unix ms -> DateTimeOffset </summary>
internal sealed class UnixMillisecondsToDateTimeOffsetJsonConverter() : UnitValueJsonConverter<DateTimeOffset>
(
    v => v.ToUnixTimeMilliseconds().ToDateTimeOffset(),
    u => u.ToUnixTimeMilliseconds()
);

/// <summary> Unix s -> DateTimeOffset </summary>
internal sealed class UnixSecondsToDateTimeOffsetJsonConverter() : UnitValueJsonConverter<DateTimeOffset>
(
    v => v.ToUnixTimeSeconds().ToDateTimeOffset(),
    u => u.ToUnixTimeSeconds()
);