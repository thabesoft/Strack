using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.XingZhe.Converters;


/// <summary>
/// 用户 Id <c>123456</c> → <see cref="XingZheUserId"/>
/// </summary>
internal sealed class XingZheUserIdConverter() : NumberToValueJsonConverter<XingZheUserId>
(
    toValue: static number => XingZheUserId.From((long)number),
    toNumber: static id => id.Value
);

/// <summary>
/// 活动 Id <c>123456</c> → <see cref="XingZheActivityId"/>
/// </summary>
internal sealed class XingZheActivityIdConverter() : NumberToValueJsonConverter<XingZheActivityId>
(
    toValue: static number => XingZheActivityId.From((long)number),
    toNumber: static id => id.Value
);