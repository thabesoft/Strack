using ThabeSoft.Strack.Hasher;

namespace ThabeSoft.Strack.Sources.Infos;


internal sealed record class FitSourceInfo : SourceInfo
{
    public required Base64String Hash
    {
        get; init => field = value
            .ThrowIfNull("哈希值不可为空");
    }
    public required HashAlgorithmType HashAlgorithm
    {
        get; init => field = value
            .ThrowIfNotDefined($"不支持的哈希算法类型: {value}");
    }
}
