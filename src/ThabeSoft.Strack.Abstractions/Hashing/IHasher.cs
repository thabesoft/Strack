namespace ThabeSoft.Strack.Hashing;


/// <summary>
/// Hash 计算
/// </summary>
public interface IHasher
{
    /// <summary>
    /// 算法类型
    /// </summary>
    HashAlgorithmType AlgorithmType { get; }

    /// <summary>
    /// 计算数据哈希
    /// </summary>
    ValueTask<Base64String> HashAsync(
        Stream source,
        CancellationToken cancellationToken = default);
}