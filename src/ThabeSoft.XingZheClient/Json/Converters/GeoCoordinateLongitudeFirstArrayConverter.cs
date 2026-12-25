using System.Collections.Immutable;
using ThabeSoft.Strack.Primitives.Json.Converters;
using ThabeSoft.Strack.Primitives.Units;

namespace ThabeSoft.XingZheClient.Json.Converters;

/// <summary>
/// <c>[[116.40, 39.90], [116.41, 39.91]]</c> → <see cref="ImmutableArray"/>&lt;<see cref="GeoCoordinate"/>&gt;
/// </summary>
internal sealed class GeoCoordinateLongitudeFirstArrayConverter :
    ArrayToImmutableArrayJsonConverter<GeoCoordinateLongitudeFirstJsonConverter, GeoCoordinate>;