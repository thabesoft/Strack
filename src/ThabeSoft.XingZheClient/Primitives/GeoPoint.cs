namespace ThabeSoft.XingZheClient.Primitives;


/// <summary>
/// 经纬度
/// </summary>
public readonly record struct GeoPoint(double Latitude, double Longitude)
{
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