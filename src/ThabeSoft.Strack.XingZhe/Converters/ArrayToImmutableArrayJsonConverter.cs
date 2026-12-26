using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThabeSoft.Strack.XingZhe.Converters;


/// <summary>
/// <c>[<typeparamref name="TValue"/>, <typeparamref name="TValue"/>, <typeparamref name="TValue"/>]</c>
/// -> <see cref="ImmutableArray"/>&lt;<typeparamref name="TValue"/>>
/// </summary>
/// <typeparam name="TConverter">值转换器类型</typeparam>
/// <typeparam name="TValue">值类型</typeparam>
public class ArrayToImmutableArrayJsonConverter<TConverter, TValue> : JsonConverter<ImmutableArray<TValue>>
    where TConverter : JsonConverter<TValue>, new()
{
    private static readonly TConverter ValueConverter = new();

    public override ImmutableArray<TValue> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("expected array");

        var builder = ImmutableArray.CreateBuilder<TValue>();

        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            var value = ValueConverter.Read(ref reader, typeToConvert, options);
            if (value is null) continue;

            builder.Add(value);
        }

        return builder.ToImmutableArray();
    }
    public override void Write(Utf8JsonWriter writer, ImmutableArray<TValue> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        foreach (var item in value)
        {
            ValueConverter.Write(writer, item, options);
        }

        writer.WriteEndArray();
    }
}