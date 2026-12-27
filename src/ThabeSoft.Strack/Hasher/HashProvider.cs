namespace ThabeSoft.Strack.Hasher;

internal sealed class HashProvider(IEnumerable<IHasher> hashers)
{
    private readonly Dictionary<HashAlgorithmType, IHasher> _hashers = hashers
        .DistinctBy(x => x.AlgorithmType)
        .ToDictionary(x => x.AlgorithmType);

    public IHasher Get(HashAlgorithmType algorithmType)
    {
        if (_hashers.TryGetValue(algorithmType, out var hasher))
            return hasher;

        throw new NotSupportedException($"不支持的哈希算法: {algorithmType}");
    }
}
