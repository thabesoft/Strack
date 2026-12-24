using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Json.Converters;


/// <summary> separator == "," ->  "Value,Value,Value" -> ImmutableArra&lt;TValue> </summary>
internal class StringSplitToImmutableArrayJsonConverter<TValue>(
        string separator,
        Func<string, TValue> toValue,
        Func<TValue, string> toString
    ) : JsonConverter<ImmutableArray<TValue>>
{
    public override ImmutableArray<TValue> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var items = reader.GetString()
            ?.Split(separator, StringSplitOptions.RemoveEmptyEntries)
            .Select(toValue)
            ?? [];

        return [.. items];
    }

    public override void Write(Utf8JsonWriter writer, ImmutableArray<TValue> value, JsonSerializerOptions options)
    {
        var itemsString = string.Join(separator, toString);
        writer.WriteStringValue(itemsString);
    }
}


/// <summary> 行者Bmp区间 segment_cadence:"0;60;80;95;160", segment_heart: "0;100;120;140;160;180;201" </summary>
internal sealed class XingZheBmpBandsToImmutableArrayJsonConverter() : StringSplitToImmutableArrayJsonConverter<Frequency>
(
    separator: ";",
    s => double.Parse(s).ToPerMinute(),
    v => ((int)v.BeatsPerMinute).ToString()
);

/// <summary> 行者功率区间 </summary>
internal sealed class XingZheWattsBandsToImmutableArrayJsonConverter() : StringSplitToImmutableArrayJsonConverter<Power>
(
    separator: ";",
    s => double.Parse(s).ToWatts(),
    v => ((int)v.Watts).ToString()
);