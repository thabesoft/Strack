using System.Collections.Immutable;
using System.Text;

namespace ThabeSoft.Strack.Export;


public interface IExporter
{
    /// <summary>
    /// 活动文件格式
    /// </summary>
    ExportFormat Format { get; }

    /// <summary>
    /// 扩展名, 不包含.   比如 gpx tcx
    /// </summary>
    string FormatExtension { get; }

    /// <summary>
    /// 导出到目标流
    /// </summary>
    /// <param name="destination">储存流</param>
    /// <param name="data">导出数据</param>
    Task ExportAsync(
        Stream destination,
        ExportData data,
        CancellationToken cancellationToken = default);
}

public static class ActivityExporterExtensions
{
    extension(IExporter exporter)
    {
        /// <summary>
        /// 导出到文件
        /// </summary>
        /// <param name="directory">目录</param>
        /// <param name="name">名称, 无需扩展名</param>
        /// <param name="data">导出数据</param>
        public async Task ExportToFileAsync(
            string directory,
            string name,
            ExportData data,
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

            await exporter.ExportAsync(fs, data, cancellationToken);
        }

        /// <summary>
        /// 导出到字符串
        /// </summary>
        /// <param name="data">导出数据</param>
        public async Task<string> ExportToStringAsync(
            ExportData data,
            CancellationToken cancellationToken = default)
        {
            await using var ms = new MemoryStream();
            await exporter.ExportAsync(ms, data, cancellationToken);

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