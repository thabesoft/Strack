using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Primitives.Units;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary>
/// 坐标点 <c>[longitude, latitude]</c> 或 <c>[latitude, longitude]</c>（由 <paramref name="longitudeFirst"/> 决定）→ <see cref="GeoPoint"/>
/// </summary>
internal class GeoCoordinateJsonConverter(bool longitudeFirst) : JsonConverter<GeoCoordinate>
{
    public override GeoCoordinate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("expected array");

        reader.Read();
        var one = reader.GetDouble();

        reader.Read();
        var two = reader.GetDouble();

        if (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException("经纬度需要两个浮点值");

        return longitudeFirst ? GeoCoordinate.From(one, two) : GeoCoordinate.From(two, one);
    }

    public override void Write(Utf8JsonWriter writer, GeoCoordinate value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        if (longitudeFirst)
        {
            writer.WriteNumberValue(value.Longitude);
            writer.WriteNumberValue(value.Latitude);
        }
        else
        {
            writer.WriteNumberValue(value.Latitude);
            writer.WriteNumberValue(value.Longitude);
        }

        writer.WriteEndArray();
    }
}

/// <summary>
/// 坐标点 <c>[longitude, latitude]</c>（经度在前，如 <c>[116.40, 39.90]</c>）→ <see cref="GeoPoint"/>
/// </summary>
internal sealed class GeoCoordinateLongitudeFirstJsonConverter() :
    GeoCoordinateJsonConverter(longitudeFirst: true);

/// <summary>
/// 坐标点 <c>[latitude, longitude]</c>（纬度在前，如 <c>[39.90, 116.40]</c>）→ <see cref="GeoPoint"/>
/// </summary>
internal sealed class GeoCoordinateLatitudeFirstJsonConverter() :
    GeoCoordinateJsonConverter(longitudeFirst: false);