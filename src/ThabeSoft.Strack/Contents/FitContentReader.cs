namespace ThabeSoft.Strack.Contents;


internal sealed class FitContentReader(HttpClient httpClient) : IContentProvider
{
    public bool CanHandle(IQuery query)
    {
        return query is FitQuery;
    }

    public async Task<Content> GetAsync(
        IQuery query,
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

            return await ReadAsync(stream, cancellationToken);
        }
        else
        {
            await using var stream = await httpClient
                .GetStreamAsync(fit.Uri.AbsoluteUri, cancellationToken);

            return await ReadAsync(stream, cancellationToken);
        }
    }


    private async Task<Content> ReadAsync(Stream stream, CancellationToken cancellationToken)
    {
        await using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken);

        //await Task.Run()
        throw new NotImplementedException();
    }

    private Content Import(Stream stream)
    {


        var decode = new Dynastream.Fit.Decode();
        decode.MesgEvent += (sender, e) =>
        {

        };
        decode.Read(stream);

        throw new NotImplementedException();

        //return new()
        //{
        //    Activity = new()
        //    {
        //        Source = new ImportFitSource()
        //        {

        //        }
        //    }
        //};
    }

    
}
