using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Repositories;

namespace ThabeSoft.Strack.UseCases;


internal sealed class ExportActivityUseCase(
        IExporterProvider exporterProvider,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    ) : IExportActivityUseCase
{
    public async Task ToFileAsync(
        ActivityId activityId,
        ExportFormat format,
        string fileName,
        string? directory = null,
        bool overwrite = false,
        CancellationToken cancellationToken = default)
    {
        var exporter = exporterProvider.Get(format);
        var exportData = await GetExportDataAsync(activityId, cancellationToken);

        await exporter.ExportToFileAsync(
            exportData,
            fileName,
            directory,
            overwrite,
            cancellationToken);
    }

    public async Task<string> ToTextAsync(
        ActivityId activityId,
        ExportFormat format,
        CancellationToken cancellationToken = default)
    {
        var exporter = exporterProvider.Get(format);
        var exportData = await GetExportDataAsync(activityId, cancellationToken);

        return await exporter
            .ExportToTextAsync(exportData, cancellationToken);
    }


    private async Task<ExportData> GetExportDataAsync(
       ActivityId activityId,
       CancellationToken cancellationToken = default)
    {
        var activity = await activityRepository
            .GetByIdAsync(activityId, cancellationToken);

        var samples = await sampleRepository
            .GetByActivityIdAsync(activityId, cancellationToken);

        return new()
        {
            Activity = activity,
            Samples = samples
        };
    }
}