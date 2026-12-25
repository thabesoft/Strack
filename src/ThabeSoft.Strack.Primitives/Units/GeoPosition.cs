namespace ThabeSoft.Strack.Primitives.Units;


/// <summary>
/// 位置
/// </summary>
public readonly record struct GeoPosition(GeoCoordinate Location, Length? Altitude);