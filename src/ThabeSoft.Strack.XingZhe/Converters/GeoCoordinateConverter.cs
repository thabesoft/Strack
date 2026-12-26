using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Primitives.Units;

namespace ThabeSoft.Strack.XingZhe.Converters;


/// <summary>
/// 坐标点 <c>[longitude, latitude]</c>  → <see cref="GeoPoint"/>
/// </summary>
internal class GeoCoordinateConverter : JsonConverter<GeoCoordinate>
{
    private readonly bool longitudeFirst = true;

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
/// <c>[[116.40, 39.90], [116.41, 39.91]]</c> → <see cref="ImmutableArray"/>&lt;<see cref="GeoCoordinate"/>&gt;
/// </summary>
internal sealed class GeoCoordinateArrayConverter :
    ArrayToImmutableArrayJsonConverter<GeoCoordinateConverter, GeoCoordinate>;