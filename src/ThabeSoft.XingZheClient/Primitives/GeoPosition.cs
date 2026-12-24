using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Primitives;


/// <summary>
/// 经纬度
/// </summary>
public readonly record struct GeoPoint
{
    public static GeoPoint From(double longitude, double latitude) => new()
    {
        Longitude = longitude,
        Latitude = latitude
    };


    /// <summary>
    /// 经度（东西，±180°）
    /// </summary>
    public required double Longitude
    {
        get; init => field = value
            .InRange(-180, 180, $"经度范围应在 [-180, 180] 之间, 当前: {value}");
    }

    /// <summary>
    /// 纬度（南北，±90°）
    /// </summary>
    public required double Latitude
    {
        get; init => field = value
            .InRange(-90, 90, $"维度范围应在 [-90, 90] 之间, 当前: {value}");
    }


    public override string ToString()
        => $"{ToDms(Latitude, isLatitude: true)}, {ToDms(Longitude, isLatitude: false)}";

    private static string ToDms(double degrees, bool isLatitude)
    {
        var direction = isLatitude
            ? (degrees >= 0 ? "N" : "S")
            : (degrees >= 0 ? "E" : "W");

        var abs = Math.Abs(degrees);
        var d = (int)abs;
        var minutesFull = (abs - d) * 60;
        var m = (int)minutesFull;
        var s = (minutesFull - m) * 60;

        return $"{d}°{m:00}′{s:00.0}″{direction}";
    }
}


/// <summary>
/// 位置
/// </summary>
public readonly record struct GeoPosition(GeoPoint Location, Length? Altitude);