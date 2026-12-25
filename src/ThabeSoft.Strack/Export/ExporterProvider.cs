namespace ThabeSoft.Strack.Export;

internal sealed class ExporterProvider(IEnumerable<IExporter> exporters) : IExporterProvider
{
    private readonly Dictionary<ExportFormat, IExporter> _exporters =
       exporters.ToDictionary(key => key.Format);

    public IExporter Get(ExportFormat format)
    {
        if (_exporters.TryGetValue(format, out var exporter))
            return exporter;

        throw new NotSupportedException($"不支持导出的格式: {format}");
    }
}