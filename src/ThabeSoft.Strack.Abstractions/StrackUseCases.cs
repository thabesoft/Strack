using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack;

public static class StrackUseCases
{
    /// <summary>
    /// 将指定活动导出到文件
    /// </summary>
    /// <param name="activityId">要导出的活动标识</param>
    /// <param name="format">导出文件格式</param>
    /// <param name="fileName">文件名，不含扩展名；扩展名由格式决定</param>
    /// <param name="directory">目标目录；为 null 时使用当前工作目录</param>
    /// <param name="overwrite">是否允许覆盖已存在的文件；为 false 时文件已存在将抛出异常</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出操作的异步任务</returns>
    public delegate Task ExportActivityToFile(
        ActivityId activityId,
        ExportFormat format,
        string fileName,
        string? directory = null,
        bool overwrite = false,
        CancellationToken cancellationToken = default);


    /// <summary>
    /// 将指定活动导出为字
    /// </summary>
    /// <param name="activityId">要导出的活动标识</param>
    /// <param name="format">导出格式</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出内容的字符串</returns>
    public delegate Task<string> ExportActivityToText(
        ActivityId activityId,
        ExportFormat format,
        CancellationToken cancellationToken = default);


    /// <summary>
    /// 从行者活动导入
    /// </summary>
    public delegate Task<ActivityId> ImportActivityFromXingZhe(
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default);
}
