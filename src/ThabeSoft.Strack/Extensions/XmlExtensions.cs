using System.Xml;

namespace ThabeSoft.Strack.Extensions;


internal static class XmlExtensions
{
    extension(XmlWriter writer)
    {
        /// <summary>
        /// 开始写入文档
        /// </summary>
        public async ValueTask<WriteDocumentScope> ScopeWriteDocumentAsync()
        {
            await writer.WriteStartDocumentAsync();
            return new WriteDocumentScope(writer);
        }

        /// <summary>
        /// 开始写入元素
        /// </summary>
        public async ValueTask<WriteElementScope> ScopeWriteElementAsync(
            string? prefix,
            string localName,
            string? ns)
        {
            await writer.WriteStartElementAsync(prefix, localName, ns);
            return new WriteElementScope(writer);
        }

        /// <summary>
        /// 写入一个字符串值元素；值为空或空白时跳过，不写入该元素
        /// </summary>
        public Task WriteOptionalStringElementAsync(
            string? prefix,
            string localName,
            string? ns,
            string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Task.CompletedTask;
            return writer.WriteElementStringAsync(prefix, localName, ns, value);
        }
    }


    public struct WriteElementScope(XmlWriter writer) : IAsyncDisposable
    {
        private int _disposed;
        public ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return ValueTask.CompletedTask;

            return new(writer.WriteEndElementAsync());
        }
    }
    public struct WriteDocumentScope(XmlWriter writer) : IAsyncDisposable
    {
        private int _disposed;
        public ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return ValueTask.CompletedTask;

            return new(writer.WriteEndDocumentAsync());
        }
    }
}