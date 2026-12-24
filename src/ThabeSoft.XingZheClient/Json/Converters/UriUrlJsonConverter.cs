using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary> url -> Uri </summary>
internal sealed class UriUrlJsonConverter : JsonConverter<Uri>
{
    public override Uri Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString();

        return Uri.TryCreate(text, UriKind.Absolute, out var uri)
            ? uri
            : throw new JsonException($"无效网址: {text}");
    }

    public override void Write(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.AbsoluteUri);
    }
}