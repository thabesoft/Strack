using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Contents.Queries;
using ThabeSoft.Strack.Contents.Serialization;
using ThabeSoft.Strack.Hashing;

namespace ThabeSoft.Strack.Shared.Extensions;


internal static class ContentExtensions
{
    extension(IEnumerable<IContentQueryHandler> contentProviders)
    {
        /// <inheritdoc/>
        /// <exception cref="NotSupportedException"></exception>
        public Task<Content> FirstCanHandleAsync(
            IContentQuery location,
            CancellationToken cancellationToken = default)
        {
            var reader = contentProviders
                .FirstOrDefault(x => x.CanHandle(location))
                ?? throw new NotSupportedException($"无法读取内容, 不支持的定位: {location}");

            return reader.HandleAsync(location, cancellationToken);
        }
    }

    extension(IEnumerable<IContentSerializer> serializers)
    {
        public IContentSerializer FirstSerializationFormat(SerializationFormat format)
        {
            return serializers
                .FirstOrDefault(x => x.Format == format)
                ?? throw new NotSupportedException($"不支持的序列化格式: {format}");
        }
    }


    extension(IEnumerable<IHasher> hashers)
    {
        public IHasher FirstHashAlgorithmType(HashAlgorithmType algorithmType)
        {
            return hashers
                .FirstOrDefault(x => x.AlgorithmType == algorithmType)
                ?? throw new NotSupportedException($"不支持的哈希算法: {algorithmType}");
        }
    }
}