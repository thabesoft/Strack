using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Json.Converters;

/// <summary> [ double, double ] -> GeoPoint </summary>
internal abstract class GeoPointJsonConverter(bool longitudeFirst) : JsonConverter<GeoPoint>
{
    public override GeoPoint Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("expected array");

        reader.Read();
        var one = reader.GetDouble();

        reader.Read();
        var two = reader.GetDouble();

        if (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException("经纬度需要两个浮点值");

        return longitudeFirst ? GeoPoint.From(one, two) : GeoPoint.From(two, one);
    }

    public override void Write(Utf8JsonWriter writer, GeoPoint value, JsonSerializerOptions options)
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

/// <summary> [ Longitude, Latitude ] -> GeoPoint </summary>
internal sealed class GeoPointLongitudeFirstJsonConverter() :
    GeoPointJsonConverter(longitudeFirst: true);

/// <summary> [ Latitude, Longitude  ] -> GeoPoint </summary>
internal sealed class GeoPointLatitudeFirstJsonConverter() :
    GeoPointJsonConverter(longitudeFirst: false);