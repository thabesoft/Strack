using System.Text;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Contents.Serialization;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Shared.Extensions;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.UseCases;


public interface IExportActivityUseCase
{
    Task ToFileAsync(ActivityId activityId, SerializationFormat format, string fileName, string? directory = null, bool overwrite = false, CancellationToken cancellationToken = default);
    Task<string> ToTextAsync(ActivityId activityId, SerializationFormat format, CancellationToken cancellationToken = default);
}


internal sealed class ExportActivityUseCase(
        ISourceRepository sourceRepository,
        IActivityRepository activityRepository,
        ISampleRepository sampleRepository,
        IEnumerable<IContentSerializer> serializers,
        IFormatExtensionProvider formatExtensionProvider
    ) : IExportActivityUseCase
{
    public async Task ToFileAsync(
        ActivityId activityId,
        SerializationFormat format,
        string fileName,
        string? directory = null,
        bool overwrite = false,
        CancellationToken cancellationToken = default)
    {
        var exporter = serializers.FirstSerializationFormat(format);
        var content = await GetExportContentAsync(activityId, cancellationToken);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        var safeName = SanitizeFileName(fileName);
        var extensionName = formatExtensionProvider.GetExtensionName(format);
        var fullPath = Path.Combine(directory ?? string.Empty, $"{safeName}.{extensionName}");
        var mode = overwrite ? FileMode.Create : FileMode.CreateNew;

        await using var fs = new FileStream(
            path: fullPath,
            mode: mode,
            access: FileAccess.Write,
            share: FileShare.Read,
            bufferSize: 4096,
            useAsync: true);

        await exporter.SerializeAsync(fs, content, cancellationToken);


        // 标准化文件名
        static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("File name cannot be empty.", nameof(name));

            // 去掉非法字符
            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(name.Where(c => !invalid.Contains(c)).ToArray());

            // 去掉首尾空白和末尾的点
            cleaned = cleaned.Trim().TrimEnd('.');

            if (cleaned.Length == 0)
                throw new ArgumentException("File name is invalid.", nameof(name));

            return cleaned;
        }
    }
    public async Task<string> ToTextAsync(
        ActivityId activityId,
        SerializationFormat format,
        CancellationToken cancellationToken = default)
    {
        var exporter = serializers.FirstSerializationFormat(format);
        var content = await GetExportContentAsync(activityId, cancellationToken);

        await using var ms = new MemoryStream();
        await exporter.SerializeAsync(ms, content, cancellationToken);

        return Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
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