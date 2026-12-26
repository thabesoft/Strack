using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThabeSoft.Strack.XingZhe.Converters;


/// <summary>
/// Json 数值转换器
/// <c>(<see cref="double"/>|<see cref="long"/>|"3.14"|"1234)</c> → <typeparamref name="TValue"/>
/// </summary>
/// <typeparam name="TValue">单位类型</typeparam>
/// <param name="toValue">转为带单位</param>
/// <param name="toNumber">转为无单位</param>
internal class NumberToValueJsonConverter<TValue>(
        Func<double, TValue> toValue,
        Func<TValue, double> toNumber
    ) : JsonConverter<TValue>
{
    public override TValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return toValue(GetNumber(ref reader));
    }
    public override void Write(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(toNumber(value));
    }

    private static double GetNumber(ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                if (reader.TryGetDouble(out var @double)) return @double;
                break;
            case JsonTokenType.String when TryParseStringNumber(reader.GetString(), out var parsed):
                return parsed;
        }

        throw new JsonException($"无效数值: {reader.TokenType}");
    }

    private static bool TryParseStringNumber(string? numberString, out double result)
    {
        return double.TryParse(
            numberString,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out result);
    }
}