using ThabeSoft.Strack.Contents;

namespace ThabeSoft.Strack.Shared.Extensions;


public static class ImporterExtensions
{
    extension(IEnumerable<IContentProvider> readers)
    {
        /// <summary>
        /// 读取
        /// </summary>
        /// <param name="location"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public Task<Content> ReadAsync(
            IQuery location,
            CancellationToken cancellationToken = default)
        {
            var reader = readers
                .FirstOrDefault(x => x.CanHandle(location))
                ?? throw new NotSupportedException($"无法读取内容, 不支持的定位: {location}");

            return reader.GetAsync(location, cancellationToken);
        }
    }
}