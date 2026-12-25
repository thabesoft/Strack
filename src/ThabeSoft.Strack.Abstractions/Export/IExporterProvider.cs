namespace ThabeSoft.Strack.Export;


public interface IExporterProvider
{
    IExporter Get(ExportFormat format);
}
