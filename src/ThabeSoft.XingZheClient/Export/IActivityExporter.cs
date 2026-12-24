using System.Text;
using ThabeSoft.XingZheClient.Activities;

namespace ThabeSoft.XingZheClient.Export;


public interface IActivityExporter
{
    /// <summary>
    /// 活动文件格式
    /// </summary>
    ActivityFileFormat Format { get; }

    /// <summary>
    /// 扩展名, 不包含.   比如 gpx tcx
    /// </summary>
    string FormatExtension { get; }


    Task ExportAsync(
        Stream destination,
        ActivityDetail detail,
        ActivitySampleCollection sampleCollection,
        CancellationToken cancellationToken = default);
}


public static class ActivityExporterExtensions
{
    extension(IActivityExporter exporter)
    {
        /// <summary>
        /// 导出到文件
        /// </summary>
        /// <param name="directory">目录</param>
        /// <param name="name">名称, 无需扩展名</param>
        /// <param name="detail">详情</param>
        /// <param name="sampleCollection">采样点集合</param>
        public async Task ExportToFileAsync(
            string directory,
            string name,
            ActivityDetail detail,
            ActivitySampleCollection sampleCollection,
            bool overwrite = false,
            CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var safeName = SanitizeFileName(name);
            var fileName = $"{safeName}.{exporter.FormatExtension}";
            var fullPath = Path.Combine(directory, fileName);
            var mode = overwrite ? FileMode.Create : FileMode.CreateNew;

            await using var fs = new FileStream(
                path: fullPath,
                mode: mode,
                access: FileAccess.Write,
                share: FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            await exporter.ExportAsync(fs, detail, sampleCollection, cancellationToken);
        }

        /// <summary>
        /// 导出到字符串
        /// </summary>
        /// <param name="detail">详情</param>
        /// <param name="sampleCollection">采样点集合</param>
        public async Task<string> ExportToStringAsync(
            ActivityDetail detail,
            ActivitySampleCollection sampleCollection,
            CancellationToken cancellationToken = default)
        {
            await using var ms = new MemoryStream();
            await exporter.ExportAsync(ms, detail, sampleCollection, cancellationToken);

            return Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
        }
    }

    private static string SanitizeFileName(string name)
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