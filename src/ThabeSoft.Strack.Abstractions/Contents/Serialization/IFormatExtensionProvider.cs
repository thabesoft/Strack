namespace ThabeSoft.Strack.Contents.Serialization;

/// <summary>
/// 序列化格式扩展名提供者
/// </summary>
public interface IFormatExtensionProvider
{
    string GetExtensionName(SerializationFormat format);
}
