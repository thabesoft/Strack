using ThabeSoft.Strack.Contents.Serialization;

namespace ThabeSoft.Strack.Serialization;


internal sealed class FormatExtensionProvider : IFormatExtensionProvider
{
    public string GetExtensionName(SerializationFormat format)
    {
        return format switch
        {
            SerializationFormat.GpxV1_1 => "gpx",
            SerializationFormat.TcxV2_0 => "tcx",
            _ => string.Empty
        };
    }
}
