using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary>
/// <c>[<typeparamref name="TValue"/>, <typeparamref name="TValue"/>, <typeparamref name="TValue"/>]</c>
/// -> <see cref="ImmutableArray"/>&lt;<typeparamref name="TValue"/>>
/// </summary>
/// <typeparam name="TConverter">值转换器类型</typeparam>
/// <typeparam name="TValue">值类型</typeparam>
internal class ArrayToImmutableArrayJsonConverter<TConverter, TValue> : JsonConverter<ImmutableArray<TValue>>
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


/// <summary>
/// <c>[1.5, 2.6, 30]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Length"/>&gt;
/// </summary>
internal sealed class MetersArrayConverter :
    ArrayToImmutableArrayJsonConverter<MetersConverter, Length>;

/// <summary>
/// <c>[1798187941, 1798187942]</c> → <see cref="ImmutableArray"/>&lt;<see cref="DateTimeOffset"/>&gt;
/// </summary>
internal sealed class UnixSecondsArrayConverter :
    ArrayToImmutableArrayJsonConverter<UnixSecondsConverter, DateTimeOffset>;

/// <summary>
/// <c>[36.0, 40.2, 28.5]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Speed"/>&gt;
/// </summary>
internal sealed class KilometersPerHourArrayConverter :
    ArrayToImmutableArrayJsonConverter<KilometersPerHourConverter, Speed>;

/// <summary>
/// <c>[85, 92, 78]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Frequency"/>&gt;
/// </summary>
internal sealed class BeatsPerMinuteArrayConverter :
    ArrayToImmutableArrayJsonConverter<BeatsPerMinuteConverter, Frequency>;

/// <summary>
/// <c>[25.5, 26.0, 24.8]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Temperature"/>&gt;
/// </summary>
internal sealed class CelsiusArrayConverter :
    ArrayToImmutableArrayJsonConverter<CelsiusConverter, Temperature>;

/// <summary>
/// <c>[220, 240, 180]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Power"/>&gt;
/// </summary>
internal sealed class WattsArrayConverter :
    ArrayToImmutableArrayJsonConverter<WattsConverter, Power>;

/// <summary>
/// <c>[0.55, 0.50, 0.52]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Percentage"/>&gt;
/// </summary>
internal sealed class PercentageArrayConverter :
    ArrayToImmutableArrayJsonConverter<PercentageConverter, Percentage>;

/// <summary>
/// <c>[65.5, 65.2, 64.8]</c> → <see cref="ImmutableArray"/>&lt;<see cref="Mass"/>&gt;
/// </summary>
internal sealed class KilogramsArrayConverter :
    ArrayToImmutableArrayJsonConverter<KilogramsConverter, Mass>;


/// <summary>
/// <c>[[116.40, 39.90], [116.41, 39.91]]</c> → <see cref="ImmutableArray"/>&lt;<see cref="GeoPoint"/>&gt;
/// </summary>
internal sealed class GeoPointLongitudeFirstArrayConverter :
    ArrayToImmutableArrayJsonConverter<GeoPointLongitudeFirstJsonConverter, GeoPoint>;