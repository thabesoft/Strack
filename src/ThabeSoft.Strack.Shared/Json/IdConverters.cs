using ThabeSoft.Strack.Sources.IGPSport;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.Shared.Json;


/// <summary>
/// 行者用户 Id <c>123456</c> → <see cref="XingZheUserId"/>
/// </summary>
public sealed class XingZheUserIdConverter() : NumberValueJsonConverter<XingZheUserId>
(
    toTarget: static number => XingZheUserId.From((long)number),
    toNumber: static id => id.Value
);

/// <summary>
/// 行者活动 Id <c>123456</c> → <see cref="XingZheActivityId"/>
/// </summary>
public sealed class XingZheActivityIdConverter() : NumberValueJsonConverter<XingZheActivityId>
(
    toTarget: static number => XingZheActivityId.From((long)number),
    toNumber: static id => id.Value
);


/// <summary>
/// 迹驰用户 Id <c>123456</c> → <see cref="IGPSportUserId"/>
/// </summary>
public sealed class IGPSportUserIdConverter() : NumberValueJsonConverter<IGPSportUserId>
(
    toTarget: static number => IGPSportUserId.From((long)number),
    toNumber: static id => id.Value
);

/// <summary>
/// 迹驰活动Id <c>123456</c> -> <see cref="IGPSportActivityId"/>
/// </summary>
public sealed class IGPSportActivityIdConverter() : NumberValueJsonConverter<IGPSportActivityId>
(
    toTarget: static number => IGPSportActivityId.From((long)number),
    toNumber: static id => id.Value
);