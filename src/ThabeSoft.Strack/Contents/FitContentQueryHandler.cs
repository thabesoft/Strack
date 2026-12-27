using Dynastream.Fit;
using ThabeSoft.Strack.Contents.Queries;
using ThabeSoft.Strack.Serialization.Fit;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Contents;


internal sealed class FitContentQueryHandler(HttpClient httpClient) : IContentQueryHandler
{
    public bool CanHandle(IContentQuery query)
    {
        return query is FitQuery;
    }

    public async Task<Content> HandleAsync(
        IContentQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is not FitQuery fit)
            throw new NotSupportedException("不支持的查询条件");

        if (fit.Uri.IsFile)
        {
            await using var stream = new FileStream(
                fit.Uri.LocalPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                4096,
                true);

            return await GetContentAsync(stream);
        }
        else
        {
            await using var stream = await httpClient
                .GetStreamAsync(fit.Uri.AbsoluteUri, cancellationToken);

            await using var ms = new MemoryStream();
            await stream.CopyToAsync(ms, cancellationToken);
            ms.Seek(0, SeekOrigin.Begin);

            return await GetContentAsync(ms);
        }


        async Task<Content> GetContentAsync(Stream stream)
        {
            var result = await FitReader.ReadAsync(stream, cancellationToken);

            return new()
            {
                Source = Source.CreateTemplate(fit.SourceInfo),
                Activity = result.Activity,
                Samples = result.Samples
            };
        }
    }
}