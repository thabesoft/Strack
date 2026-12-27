using ThabeSoft.Strack.Contents.Queries;

namespace ThabeSoft.Strack.Contents;


/// <summary>
/// 内容查询处理器
/// </summary>
public interface IContentQueryHandler
{
    /// <summary>
    /// 是否能处理该查询
    /// </summary>
    bool CanHandle(IContentQuery query);

    /// <summary>
    /// 获取内容
    /// </summary>
    Task<Content> HandleAsync(
        IContentQuery query,
        CancellationToken cancellationToken = default);
}