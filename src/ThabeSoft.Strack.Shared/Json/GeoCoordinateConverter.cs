using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.Shared.Json;


public enum GeoCoordinateOrder
{
    LongitudeFirst,
    LatitudeFirst
}

/// <summary>
/// 坐标点 <c>[longitude, latitude]</c> 或 <c>[latitude, longitude]</c> → <see cref="GeoCoordinate"/>
/// </summary>
public class GeoCoordinateConverter : JsonConverter<GeoCoordinate>
{
    private readonly GeoCoordinateOrder _order;

    public GeoCoordinateConverter(GeoCoordinateOrder order)
    {
        if (!Enum.IsDefined(order))
            throw new ArgumentOutOfRangeException(nameof(order), order, $"未知的坐标顺序: {order}");
        
        _order = order;
    }

    public override GeoCoordinate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("expected array");

        reader.Read();
        var first = reader.GetDouble();

        reader.Read();
        var last = reader.GetDouble();

        if (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException("经纬度需要两个浮点值");

        return _order switch
        {
            GeoCoordinateOrder.LongitudeFirst => GeoCoordinate.From(longitude: first, latitude: last),
            _ => GeoCoordinate.From(longitude: last, latitude: first)
        };
    }

    public override void Write(Utf8JsonWriter writer, GeoCoordinate value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        switch (_order)
        {
            case GeoCoordinateOrder.LongitudeFirst:
                writer.WriteNumberValue(value.Longitude);
                writer.WriteNumberValue(value.Latitude);
                break;

            default:
                writer.WriteNumberValue(value.Latitude);
                writer.WriteNumberValue(value.Longitude);
                break;
        }

        writer.WriteEndArray();
    }
}


/// <summary>
/// 坐标点 <c>[longitude, latitude]</c> → <see cref="GeoCoordinate"/>
/// </summary>
public sealed class GeoCoordinateLongitudeFirstConverter() :
    GeoCoordinateConverter(GeoCoordinateOrder.LongitudeFirst);

/// <summary>
/// 坐标点 <c>[latitude, longitude]</c> → <see cref="GeoCoordinate"/>
/// </summary>
public sealed class GeoCoordinateLatitudeFirstConverter() :
    GeoCoordinateConverter(GeoCoordinateOrder.LatitudeFirst);



/// <summary>
/// <c>[[116.40, 39.90], [116.41, 39.91]]</c> → <see cref="ImmutableArray"/>&lt;<see cref="GeoCoordinate"/>&gt;
/// </summary>
public sealed class GeoCoordinateLongitudeFirstArrayConverter :
    ArrayToImmutableArrayJsonConverter<GeoCoordinateLongitudeFirstConverter, GeoCoordinate>;