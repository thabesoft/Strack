using System.Collections.Immutable;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.Shared.Json;


/// <summary>
/// <c>10</c> m/s → <see cref="Speed"/>
/// </summary>
public sealed class MetersPerSecondConverter() : NumberValueJsonConverter<Speed>
(
    Speed.FromMetersPerSecond,
    toNumber: static unit => unit.MetersPerSecond
);
/// <summary>
/// <c>[36.0, 40.2, 28.5]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Speed"/>&gt;
/// </summary>
public sealed class MetersPerSecondArrayConverter :
    ArrayToImmutableArrayJsonConverter<MetersPerSecondConverter, Speed>;


/// <summary>
/// <c>100.5</c> m → <see cref="Length"/>
/// </summary>
public sealed class MetersConverter() : NumberValueJsonConverter<Length>
(
    Length.FromMeters,
    toNumber: static unit => unit.Meters
);
/// <summary>
/// <c>[1.5, 2.6, 30]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Length"/>&gt;
/// </summary>
public sealed class MetersArrayConverter :
    ArrayToImmutableArrayJsonConverter<MetersConverter, Length>;



/// <summary>
/// <c>85</c> bpm → <see cref="Frequency"/>
/// </summary>
public sealed class BeatsPerMinuteConverter() : NumberValueJsonConverter<Frequency>
(
    Frequency.FromBeatsPerMinute,
    toNumber: static unit => unit.BeatsPerMinute
);
/// <summary>
/// <c>[85, 92, 78]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Frequency"/>&gt;
/// </summary>
public sealed class BeatsPerMinuteArrayConverter :
    ArrayToImmutableArrayJsonConverter<BeatsPerMinuteConverter, Frequency>;



/// <summary>
/// <c>25.5</c> ℃ → <see cref="Temperature"/>
/// </summary>
public sealed class CelsiusConverter() : NumberValueJsonConverter<Temperature>
(
    Temperature.FromCelsius,
    toNumber: static unit => unit.Celsius
);
/// <summary>
/// <c>[25.5, 26.0, 24.8]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Temperature"/>&gt;
/// </summary>
public sealed class CelsiusArrayConverter :
    ArrayToImmutableArrayJsonConverter<CelsiusConverter, Temperature>;



/// <summary>
/// <c>220</c> W → <see cref="Power"/>
/// </summary>
public sealed class WattsConverter() : NumberValueJsonConverter<Power>
(
    Power.FromWatts,
    toNumber: static unit => unit.Watts
);
/// <summary>
/// <c>[220, 240, 180]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Power"/>&gt;
/// </summary>
public sealed class WattsArrayConverter :
    ArrayToImmutableArrayJsonConverter<WattsConverter, Power>;



/// <summary>
/// <c>0.55</c> % → <see cref="Percentage"/>
/// </summary>
public sealed class PercentageConverter() : NumberValueJsonConverter<Percentage>
(
    Percentage.FromValue,
    toNumber: static unit => unit.Value
);
/// <summary>
/// <c>[0.55, 0.50, 0.52]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Percentage"/>&gt;
/// </summary>
public sealed class PercentageArrayConverter :
    ArrayToImmutableArrayJsonConverter<PercentageConverter, Percentage>;



/// <summary>
/// <c>1798187941</c> Unix s → <see cref="DateTimeOffset"/>
/// </summary>
public sealed class UnixSecondsConverter() : NumberValueJsonConverter<DateTimeOffset>
(
    toTarget: static value => UnixTime.FromSeconds((long)value).ToDateTimeOffset(),
    toNumber: static unit => unit.ToUnixTimeSeconds()
);
/// <summary>
/// <c>[1798187941, 1798187942]</c> → <see cref="ImmutableArray"/>&lt;<see cref="DateTimeOffset"/>&gt;
/// </summary>
public sealed class UnixSecondsArrayConverter :
    ArrayToImmutableArrayJsonConverter<UnixSecondsConverter, DateTimeOffset>;



/// <summary>
/// <c>3600</c> s → <see cref="TimeSpan"/>
/// </summary>
public sealed class SecondsConverter() : NumberValueJsonConverter<TimeSpan>
(
    TimeSpan.FromSeconds,
    toNumber: static unit => unit.TotalSeconds
);

/// <summary>
/// <c>1798187941000</c> Unix ms → <see cref="DateTimeOffset"/>
/// </summary>
public sealed class UnixMillisecondsConverter() : NumberValueJsonConverter<DateTimeOffset>
(
    toTarget: static value => UnixTime.FromMilliseconds((long)value).ToDateTimeOffset(),
    toNumber: static unit => unit.ToUnixTimeMilliseconds()
);
