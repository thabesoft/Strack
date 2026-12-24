namespace ThabeSoft.XingZheClient.Export;


public interface IActivityExporterProvider
{
    IActivityExporter Get(ActivityFileFormat format);
}

internal sealed class ActivityExporterProvider(IEnumerable<IActivityExporter> exporters) : IActivityExporterProvider
{
    private readonly Dictionary<ActivityFileFormat, IActivityExporter> _exporters =
       exporters.ToDictionary(key => key.Format);

    public IActivityExporter Get(ActivityFileFormat format)
    {
        if (_exporters.TryGetValue(format, out var exporter))
            return exporter;

        throw new NotSupportedException($"不支持导出的格式: {format}");
    }
}