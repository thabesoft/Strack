using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Primitives.Json.Converters;
using ThabeSoft.Strack.Primitives.Units;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary>
/// Json字符串自定义转换器 <see cref="string"/> → <typeparamref name="TValue"/>
/// </summary>
/// <typeparam name="TValue">值类型</typeparam>
/// <param name="toValue">转为值</param>
/// <param name="toString">转为字符串</param>
internal class StringValueJsonConverter<TValue>(
        Func<string, TValue> toValue,
        Func<TValue, string> toString
    ) : JsonConverter<TValue>
{
    public override TValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString();

        try
        {
            return toValue(text ?? string.Empty);
        }
        catch (JsonException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new JsonException($"Json值反序列化失败: {text}", ex);
        }
    }

    public override void Write(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options)
    {
        try
        {
            var text = toString(value);
            writer.WriteStringValue(text);
        }
        catch (JsonException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new JsonException($"Json值序列化失败: {value}", ex);
        }
    }
}

/// <summary>
/// <c>"https://example.com/path"</c>  → <see cref="Uri"/>
/// </summary>
internal sealed class UrlToUriConverter() : StringValueJsonConverter<Uri>
(
    toValue: static text => new(text, UriKind.Absolute),
    toString: static value => value.AbsoluteUri
);

/// <summary>
/// 北京时间 <c>"2026-12-25 16:39:01"</c> → <see cref="DateTimeOffset"/>(UTC+8)
/// </summary>
internal sealed class AsiaShanghaiToDateTimeOffsetConverter() : StringValueJsonConverter<DateTimeOffset>
(
    toValue: static text => new DateTimeOffset(DateTime.ParseExact(text, FormatString, CultureInfo), Offset),
    toString: static value => value.ToOffset(Offset).ToString(FormatString, CultureInfo)
)
{
    private const string FormatString = "yyyy-MM-dd HH:mm:ss";
    private static CultureInfo CultureInfo { get; } = CultureInfo.InvariantCulture;
    private static TimeSpan Offset { get; } = TimeSpan.FromHours(8);
}



/// <summary>
/// <c>"Value,Value,Value"</c> → <see cref="ImmutableArray{T}"/>
/// </summary>
/// <typeparam name="TValue">值类型</typeparam>
/// <param name="separator">分割符</param>
/// <param name="toValue">转为值</param>
/// <param name="toString">转为字符串</param>
internal class StringValueSplitToImmutableArrayJsonConverter<TValue>(
        string separator,
        Func<string, TValue> toValue,
        Func<TValue, string> toString
    ) : StringValueJsonConverter<ImmutableArray<TValue>>
(
    toValue: text => [.. text.Split(separator, StringSplitOptions.RemoveEmptyEntries).Select(toValue)],
    toString: value => string.Join(separator, value.Select(toString))
);
/// <summary>
/// 行者 Bmp 区间 <c>"0;60;80;95;160"</c> → <see cref="ImmutableArray"/>&lt;<see cref="Frequency"/>>
/// </summary>
internal sealed class BmpBandsConverter() : StringValueSplitToImmutableArrayJsonConverter<Frequency>
(
    separator: ";",
    toValue: static text => Frequency.FromBeatsPerMinute(double.Parse(text)),
    toString: static value => ((int)value.BeatsPerMinute).ToString()
);
/// <summary>
/// 行者功率区间 <c>"0;60;80;95;160"</c> → <see cref="ImmutableArray"/>&lt;<see cref="Frequency"/>>
/// </summary>
internal sealed class WattsBandsConverter() : StringValueSplitToImmutableArrayJsonConverter<Power>
(
    separator: ";",
    toValue: static text => Power.FromWatts(double.Parse(text)),
    toString: static value => ((int)value.Watts).ToString()
);
