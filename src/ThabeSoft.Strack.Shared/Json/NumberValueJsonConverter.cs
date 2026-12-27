using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThabeSoft.Strack.Shared.Json;


/// <summary>
/// Json 数值转换器
/// <c>(<see cref="double"/>|<see cref="long"/>|"3.14"|"1234)</c> → <typeparamref name="TTarget"/>
/// </summary>
/// <typeparam name="TTarget">目标类型</typeparam>
/// <param name="toTarget">转为目标类型</param>
/// <param name="toNumber">转为数字</param>
public class NumberValueJsonConverter<TTarget>(
        Func<double, TTarget> toTarget,
        Func<TTarget, double> toNumber
    ) : JsonConverter<TTarget>
{
    public override TTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return toTarget(GetNumber(ref reader));
    }
    public override void Write(Utf8JsonWriter writer, TTarget value, JsonSerializerOptions options)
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