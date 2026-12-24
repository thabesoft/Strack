using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary> [Value, Value, Value] -> ImmutableArra&lt;TValue> </summary>
internal sealed class ArrayToImmutableArrayJsonConverter<TValueConveter, TValue> :
    JsonConverter<ImmutableArray<TValue>>
    where TValueConveter : JsonConverter<TValue>
{
    private static readonly Dictionary<Type, JsonConverter> _valueConverters = new()
    {
        { typeof(MetersToLengthJsonConverter) , new MetersToLengthJsonConverter() },
        { typeof(UnixSecondsToDateTimeOffsetJsonConverter) , new UnixSecondsToDateTimeOffsetJsonConverter() },
        { typeof(KilometersPerHourToSpeedJsonConverter) , new KilometersPerHourToSpeedJsonConverter() },
        { typeof(GeoPointLongitudeFirstJsonConverter) , new GeoPointLongitudeFirstJsonConverter() },
        { typeof(BeatsPerMinuteToFrequencyJsonConverter) , new BeatsPerMinuteToFrequencyJsonConverter() },
        { typeof(CelsiusToTemperatureJsonConverter) , new CelsiusToTemperatureJsonConverter() },
        { typeof(WattsToPowerJsonConverter) , new WattsToPowerJsonConverter() },
        { typeof(PercentageJsonConverter) , new PercentageJsonConverter() },
        { typeof(KilogramsToMassJsonConverter) , new KilogramsToMassJsonConverter() },
    };


    private readonly TValueConveter _valueConverter;
    public ArrayToImmutableArrayJsonConverter()
    {
        if (!_valueConverters.TryGetValue(typeof(TValueConveter), out var converter))
            throw new NotSupportedException($"ImmutableArrayJsonConverter<T> 不支持该类型: {typeof(TValueConveter)}");

        if (converter is not TValueConveter tConverter)
            throw new InvalidOperationException("ImmutableArrayJsonConverter<T> 内部转换器无法处理该类型: {{typeof(TValueConveter)}}");

        _valueConverter = tConverter;
    }

    public override ImmutableArray<TValue> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("expected array");

        var list = new List<TValue>();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            var value = _valueConverter.Read(ref reader, typeToConvert, options);
            if (value is null) continue;

            list.Add(value);
        }

        return [.. list];
    }

    public override void Write(Utf8JsonWriter writer, ImmutableArray<TValue> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        foreach (var item in value)
        {
            _valueConverter.Write(writer, item, options);
        }

        writer.WriteEndArray();
    }
}