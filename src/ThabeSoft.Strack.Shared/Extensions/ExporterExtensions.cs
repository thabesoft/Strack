using System.Text;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Export;

namespace ThabeSoft.Strack.Shared.Extensions;

public static class ExporterExtensions
{
    extension(IExporter exporter)
    {
        /// <summary>
        /// 导出到文件
        /// </summary>
        /// <param name="directory">目录</param>
        /// <param name="fileName">名称, 无需扩展名</param>
        /// <param name="data">导出数据</param>
        public async Task ExportToFileAsync(
            Content content,
            string fileName,
            string? directory = null,
            bool overwrite = false,
            CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var safeName = SanitizeFileName(fileName);
            var fullPath = Path.Combine(directory ?? string.Empty, $"{safeName}.{exporter.FormatExtension}");
            var mode = overwrite ? FileMode.Create : FileMode.CreateNew;

            await using var fs = new FileStream(
                path: fullPath,
                mode: mode,
                access: FileAccess.Write,
                share: FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            await exporter.ExportAsync(fs, content, cancellationToken);
        }

        /// <summary>
        /// 导出到字符串
        /// </summary>
        /// <param name="content">导出数据</param>
        public async Task<string> ExportToTextAsync(
            Content content,
            CancellationToken cancellationToken = default)
        {
            await using var ms = new MemoryStream();
            await exporter.ExportAsync(ms, content, cancellationToken);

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