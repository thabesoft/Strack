using System.Collections.Immutable;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.XingZhe.Converters;


/// <summary>
/// <c>10</c> m/s → <see cref="Speed"/>
/// </summary>
internal sealed class MetersPerSecondConverter() : NumberToValueJsonConverter<Speed>
(
    Speed.FromMetersPerSecond,
    toNumber: static unit => unit.MetersPerSecond
);
/// <summary>
/// <c>[36.0, 40.2, 28.5]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Speed"/>&gt;
/// </summary>
internal sealed class MetersPerSecondArrayConverter :
    ArrayToImmutableArrayJsonConverter<MetersPerSecondConverter, Speed>;


/// <summary>
/// <c>100.5</c> m → <see cref="Length"/>
/// </summary>
internal sealed class MetersConverter() : NumberToValueJsonConverter<Length>
(
    Length.FromMeters,
    toNumber: static unit => unit.Meters
);
/// <summary>
/// <c>[1.5, 2.6, 30]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Length"/>&gt;
/// </summary>
internal sealed class MetersArrayConverter :
    ArrayToImmutableArrayJsonConverter<MetersConverter, Length>;



/// <summary>
/// <c>85</c> bpm → <see cref="Frequency"/>
/// </summary>
internal sealed class BeatsPerMinuteConverter() : NumberToValueJsonConverter<Frequency>
(
    Frequency.FromBeatsPerMinute,
    toNumber: static unit => unit.BeatsPerMinute
);
/// <summary>
/// <c>[85, 92, 78]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Frequency"/>&gt;
/// </summary>
internal sealed class BeatsPerMinuteArrayConverter :
    ArrayToImmutableArrayJsonConverter<BeatsPerMinuteConverter, Frequency>;



/// <summary>
/// <c>25.5</c> ℃ → <see cref="Temperature"/>
/// </summary>
internal sealed class CelsiusConverter() : NumberToValueJsonConverter<Temperature>
(
    Temperature.FromCelsius,
    toNumber: static unit => unit.Celsius
);
/// <summary>
/// <c>[25.5, 26.0, 24.8]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Temperature"/>&gt;
/// </summary>
internal sealed class CelsiusArrayConverter :
    ArrayToImmutableArrayJsonConverter<CelsiusConverter, Temperature>;



/// <summary>
/// <c>220</c> W → <see cref="Power"/>
/// </summary>
internal sealed class WattsConverter() : NumberToValueJsonConverter<Power>
(
    Power.FromWatts,
    toNumber: static unit => unit.Watts
);
/// <summary>
/// <c>[220, 240, 180]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Power"/>&gt;
/// </summary>
internal sealed class WattsArrayConverter :
    ArrayToImmutableArrayJsonConverter<WattsConverter, Power>;



/// <summary>
/// <c>0.55</c> % → <see cref="Percentage"/>
/// </summary>
internal sealed class PercentageConverter() : NumberToValueJsonConverter<Percentage>
(
    Percentage.FromValue,
    toNumber: static unit => unit.Value
);
/// <summary>
/// <c>[0.55, 0.50, 0.52]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Percentage"/>&gt;
/// </summary>
internal sealed class PercentageArrayConverter :
    ArrayToImmutableArrayJsonConverter<PercentageConverter, Percentage>;



/// <summary>
/// <c>1798187941</c> Unix s → <see cref="DateTimeOffset"/>
/// </summary>
internal sealed class UnixSecondsConverter() : NumberToValueJsonConverter<DateTimeOffset>
(
    toValue: static value => value.ToUnixTimeSeconds().ToDateTimeOffset(),
    toNumber: static unit => unit.ToUnixTimeSeconds()
);
/// <summary>
/// <c>[1798187941, 1798187942]</c> → <see cref="ImmutableArray"/>&lt;<see cref="DateTimeOffset"/>&gt;
/// </summary>
internal sealed class UnixSecondsArrayConverter :
    ArrayToImmutableArrayJsonConverter<UnixSecondsConverter, DateTimeOffset>;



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
