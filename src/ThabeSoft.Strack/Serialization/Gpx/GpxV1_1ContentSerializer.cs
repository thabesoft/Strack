using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Contents.Serialization;

namespace ThabeSoft.Strack.Serialization.Gpx;


/// <summary>
/// 导出为 Gpx1.1
/// </summary>
internal sealed class GpxV1_1ContentSerializer : IContentSerializer
{
    public SerializationFormat Format => SerializationFormat.GpxV1_1;

    public Task SerializeAsync(
        Stream destination,
        Content content,
        CancellationToken cancellationToken = default)
    {
        return GpxV1_1Writer.WriteAsync(destination, content, cancellationToken);
    }
}