using System.Security.Cryptography;

namespace ThabeSoft.Strack.Hashing;


internal sealed class SHA256Hasher : IHasher
{
    public HashAlgorithmType AlgorithmType { get; } = HashAlgorithmType.SHA256;

    public async ValueTask<Base64String> HashAsync(Stream source, CancellationToken cancellationToken = default)
    {
        var data = await SHA256.HashDataAsync(source, cancellationToken);
        return Base64String.Create(data);
    }
}
