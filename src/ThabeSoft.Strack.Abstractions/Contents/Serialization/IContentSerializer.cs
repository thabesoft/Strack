using ThabeSoft.Strack.Contents;

namespace ThabeSoft.Strack.Contents.Serialization;


public interface IContentSerializer
{
    /// <summary>
    /// 能处理的格式
    /// </summary>
    SerializationFormat Format { get; }

    /// <summary>
    /// 序列化到目标流
    /// </summary>
    /// <param name="destination">储存流</param>
    /// <param name="content">导出数据</param>
    Task SerializeAsync(
        Stream destination,
        Content content,
        CancellationToken cancellationToken = default);
}