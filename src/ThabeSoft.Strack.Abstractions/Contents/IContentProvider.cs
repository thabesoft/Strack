namespace ThabeSoft.Strack.Contents;


/// <summary>
/// 根据查询条件获取内容
/// </summary>
public interface IContentProvider
{
    /// <summary>
    /// 是否能处理该查询
    /// </summary>
    bool CanHandle(IQuery query);

    /// <summary>
    /// 获取内容
    /// </summary>
    Task<Content> GetAsync(
        IQuery query,
        CancellationToken cancellationToken = default);
}