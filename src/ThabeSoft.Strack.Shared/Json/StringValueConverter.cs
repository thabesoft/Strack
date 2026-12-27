using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThabeSoft.Strack.Shared.Json;


/// <summary>
/// Json 字符串转换器
/// <c>"Abc" 或 "1234"</c> → <typeparamref name="TTarget"/>
/// </summary>
/// <typeparam name="TTarget">目标类型</typeparam>
/// <param name="toTarget">转为目标类型</param>
/// <param name="toString">转为字符串</param>
public class StringValueConverter<TTarget>(
        Func<string?, TTarget> toTarget,
        Func<TTarget, string?> toString
    ) : JsonConverter<TTarget>
{
    public override TTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return toTarget(reader.GetString());
    }
    public override void Write(Utf8JsonWriter writer, TTarget value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(toString(value));
    }
}

/// <summary>
/// 将实现了 <see cref="IParsable{TSelf}"/> 和 <see cref="IFormattable"/> 的类型
/// 适配为字符串值 JSON 转换器：读取时用 <c>Parse</c> 解析，写入时用 <c>ToString</c> 格式化。
/// </summary>
/// <typeparam name="TTarget">目标类型，需支持字符串解析和格式化输出。</typeparam>
/// <param name="format">写入 JSON 时使用的格式字符串，可为 null。</param>
/// <param name="formatProvider">解析和格式化时使用的格式提供程序，可为 null。</param>
public class ParsableConverter<TTarget>(string? format = null, IFormatProvider? formatProvider = null) : StringValueConverter<TTarget>
(
    toTarget: str => TTarget.Parse(str ?? string.Empty, formatProvider),
    toString: target => target.ToString(format, formatProvider)

) where TTarget : IParsable<TTarget>, IFormattable;


/// <summary>
/// Json 字符串转换器 <c>"1234"</c> → <typeparamref name="TNumber"/>
/// </summary>
/// <typeparam name="TNumber">数字类型</typeparam>
public class StringNumberConverter<TNumber>() : ParsableConverter<TNumber>(null, null)
    where TNumber : INumber<TNumber>;


/// <summary>
/// 将 <see cref="DateTimeOffset"/> 按指定格式与固定偏移量进行 JSON 字符串读写
/// 读取时按 <paramref name="format"/> 精确解析，并赋予固定 <paramref name="offset"/>；
/// 写入时先转为 UTC，再转到指定 <paramref name="offset"/> 后格式化输出
/// </summary>
/// <param name="format">日期时间格式字符串，读写共用。</param>
/// <param name="offset">固定时区偏移，例如中国时间用 <c>TimeSpan.FromHours(8)</c></param>
public class StringTimeJsonConverter(string format, IFormatProvider? formatProvider, TimeSpan offset) :
    StringValueConverter<DateTimeOffset>
    (
        toTarget: str => new DateTimeOffset(DateTime.ParseExact(str ?? string.Empty, format, formatProvider), offset),
        toString: target => target.ToUniversalTime().ToOffset(offset).ToString(format, formatProvider)
    )
{
    /// <summary>
    /// 使用指定格式和格式提供程序，偏移默认为 <see cref="TimeSpan.Zero"/>
    /// </summary>
    public StringTimeJsonConverter(string format, IFormatProvider? formatProvider = null) :
        this(format, formatProvider, TimeSpan.Zero)
    { }

    /// <summary>
    /// 使用指定格式和固定偏移，格式提供程序为 null
    /// </summary>
    public StringTimeJsonConverter(string format, TimeSpan offset) :
        this(format, null, offset)
    { }
}


/// <summary>
/// 将 <see cref="Uri"/> 按绝对 URI 字符串进行 JSON 读写。
/// 读取时按 <see cref="UriKind.Absolute"/> 解析字符串；
/// 写入时输出 <see cref="Uri.AbsoluteUri"/>。
/// </summary>
public class StringUrlJsonConverter() : StringValueConverter<Uri>
(
    toTarget: url => new Uri(url ?? string.Empty, UriKind.Absolute),
    toString: uri => uri.AbsoluteUri
);