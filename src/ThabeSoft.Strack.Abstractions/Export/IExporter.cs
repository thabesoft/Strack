using ThabeSoft.Strack.Contents;

namespace ThabeSoft.Strack.Export;


public interface IExporter
{
    /// <summary>
    /// 活动文件格式
    /// </summary>
    ExportFormatType FormatType { get; }

    /// <summary>
    /// 扩展名, 不包含.   比如 gpx tcx
    /// </summary>
    string FormatExtension { get; }

    /// <summary>
    /// 导出到目标流
    /// </summary>
    /// <param name="destination">储存流</param>
    /// <param name="content">导出数据</param>
    Task ExportAsync(
        Stream destination,
        Content content,
        CancellationToken cancellationToken = default);
}