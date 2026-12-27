using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Shared.Extensions;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.UseCases;


public sealed class ExportActivityUseCase(
        IExporterProvider exporterProvider,
        ISourceRepository sourceRepository,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository
    )
{
    public async Task ToFileAsync(
        ActivityId activityId,
        ExportFormatType format,
        string fileName,
        string? directory = null,
        bool overwrite = false,
        CancellationToken cancellationToken = default)
    {
        var exporter = exporterProvider.Get(format);
        var exportData = await GetExportContentAsync(activityId, cancellationToken);

        await exporter.ExportToFileAsync(
            exportData,
            fileName,
            directory,
            overwrite,
            cancellationToken);
    }

    public async Task<string> ToTextAsync(
        ActivityId activityId,
        ExportFormatType format,
        CancellationToken cancellationToken = default)
    {
        var exporter = exporterProvider.Get(format);
        var exportData = await GetExportContentAsync(activityId, cancellationToken);

        return await exporter
            .ExportToTextAsync(exportData, cancellationToken);
    }


    private async Task<Content> GetExportContentAsync(
       ActivityId activityId,
       CancellationToken cancellationToken = default)
    {
        var activity = await activityRepository
            .GetByIdAsync(activityId, cancellationToken);

        var source = await sourceRepository
            .GetByIdAsync(activity.SourceId, cancellationToken);

        var samples = await sampleRepository
            .GetByActivityIdAsync(activityId, cancellationToken);

        return new()
        {
            Source = source,
            Activity = activity,
            Samples = samples
        };
    }
}
