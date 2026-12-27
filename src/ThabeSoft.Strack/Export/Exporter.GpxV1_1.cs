using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Export.Converters;

namespace ThabeSoft.Strack.Export;


/// <summary>
/// 导出为 Gpx1.1
/// </summary>
internal sealed class GpxV1_1Exporter : IExporter
{
    public ExportFormatType FormatType => ExportFormatType.GpxV1_1;
    public string FormatExtension => "gpx";


    public Task ExportAsync(
        Stream destination,
        Content content,
        CancellationToken cancellationToken = default)
    {
        return GpxV1_1Converter.WriteAsync(destination, content, cancellationToken);
    }
}