namespace ThabeSoft.Strack.Export;

internal sealed class ExporterProvider(IEnumerable<IExporter> exporters) : IExporterProvider
{
    private readonly Dictionary<ExportFormatType, IExporter> _exporters = exporters
        .DistinctBy(x => x.FormatType)
        .ToDictionary(key => key.FormatType);

    public IExporter Get(ExportFormatType formatType)
    {
        if (_exporters.TryGetValue(formatType, out var exporter))
            return exporter;

        throw new NotSupportedException($"不支持导出的格式: {formatType}");
    }
}