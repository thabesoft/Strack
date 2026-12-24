using System.Xml.Linq;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Export;


/// <summary>
/// 导出为 Tcx2.0
/// </summary>
internal sealed class TcxV2_0ActivityExporter : IActivityExporter
{
    public ActivityFileFormat Format => ActivityFileFormat.TcxV2_0;
    public string FormatExtension => "tcx";


    public Task ExportAsync(
        Stream destination,
        ActivityDetail detail,
        ActivitySampleCollection sampleCollection,
        CancellationToken cancellationToken = default)
    {
        var xDocument = ToXDocument(detail, sampleCollection);
        return xDocument.SaveAsync(destination, SaveOptions.None, cancellationToken);
    }


    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// <?xml version="1.0" encoding="UTF-8"?>
    /// <TrainingCenterDatabase
    ///    xmlns = "http://www.garmin.com/xmlschemas/TrainingCenterDatabase/v2"
    ///    xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
    ///    xsi:schemaLocation="http://www.garmin.com/xmlschemas/TrainingCenterDatabase/v2
    ///    http://www.garmin.com/xmlschemas/TrainingCenterDatabasev2.xsd">
    ///  <Activities>
    ///    <Activity Sport = "Biking" >
    ///      < Id > 2023 - 11 - 12T02:20:50Z</Id>
    ///      <Lap StartTime = "2023-11-12T02:20:50Z" >
    ///        < TotalTimeSeconds > 23610 </ TotalTimeSeconds >
    ///        < DistanceMeters > 82793.46 </ DistanceMeters >
    ///        < Calories > 0 </ Calories >
    ///        < AverageHeartRateBpm >
    ///          < Value > 153 </ Value >
    ///        </ AverageHeartRateBpm >
    ///        < MaximumHeartRateBpm >
    ///          < Value > 183 </ Value >
    ///        </ MaximumHeartRateBpm >
    ///        < Track >
    ///          < Trackpoint >
    ///            < Time > 2023 - 11 - 12T02:20:50Z</Time>
    ///            <Position>
    ///              <LatitudeDegrees>34.673688</LatitudeDegrees>
    ///              <LongitudeDegrees>112.461741</LongitudeDegrees>
    ///            </Position>
    ///            <AltitudeMeters>90</AltitudeMeters>
    ///            <DistanceMeters>0</DistanceMeters>
    ///            <HeartRateBpm>
    ///              <Value>149</Value>
    ///            </HeartRateBpm>
    ///            <Cadence>31</Cadence>
    ///            <Extensions>
    ///              <TPX xmlns = "http://www.garmin.com/xmlschemas/ActivityExtension/v2" >
    ///                < Speed > 0 </ Speed >
    ///                < Watts > 0 </ Watts >
    ///              </ TPX >
    ///            </ Extensions >
    ///          </ Trackpoint >
    ///        </ Track >
    ///      </ Lap >
    ///    </ Activity >
    ///  </ Activities >
    ///</ TrainingCenterDatabase >
    /// </remarks>
    /// <param name="detail"></param>
    /// <param name="sampleCollection"></param>
    /// <returns></returns>
    public static XDocument ToXDocument(ActivityDetail detail, ActivitySampleCollection sampleCollection)
    {
        XNamespace ns = "http://www.garmin.com/xmlschemas/TrainingCenterDatabase/v2";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var gpx = new XElement(ns + "gpx",
            new XAttribute(XNamespace.Xmlns + "xsi", xsi),
            new XAttribute(xsi + "schemaLocation", "http://www.garmin.com/xmlschemas/TrainingCenterDatabase/v2  http://www.garmin.com/xmlschemas/TrainingCenterDatabasev2.xsd"),

            new XElement(ns + "Activities",
                new XElement(ns + "Activity",
                    new XAttribute("Sport", FormatSportType(detail.SportType)),

                    new XElement(ns + "Id", FormatDateTime(detail.StartTime)),

                    new XElement(ns + "Lap",
                        from p in sampleCollection.Samples
                        where p.Position is not null
                        let lat = p.Position!.Value.Location.Latitude
                        let lng = p.Position!.Value.Location.Longitude
                        let ele = p.Position!.Value.Altitude?.Meters
                        let time = FormatDateTime(p.Timestamp.UtcDateTime)
                        let speed = p.Speed?.MetersPerSecond
                        let cadence = p.Cadence?.PerMinute
                        let heartrate = p.Heartrate?.PerMinute
                        let power = p.Power?.Watts
                        select new XElement(ns + "trkpt",
                            new XAttribute("lat", lat),
                            new XAttribute("lon", lng),
                            XElement.Optional(ns + "time", time),
                            XElement.Optional(ns + "ele", ele),
                            XElement.Optional(ns + "extensions",
                                XElement.Optional(ns + "speed", speed),
                                XElement.Optional(ns + "cadence", cadence),
                                XElement.Optional(ns + "heartrate", heartrate),
                                XElement.Optional(ns + "power", power)
                            )
                        )
                    )
                )
            )
        );

        return new XDocument(new XDeclaration("1.0", "UTF-8", null), gpx);


        // 格式化时间
        static string FormatDateTime(DateTimeOffset dateTime) => dateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
        // 格式化运动类型
        static string FormatSportType(ActivityType type)
        {
            return type switch
            {
                ActivityType.Cycling => "Biking",
                _ => ""
            };
        }
    }
}