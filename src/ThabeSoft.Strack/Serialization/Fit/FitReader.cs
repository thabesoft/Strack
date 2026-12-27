using ThabeSoft.Strack.Contents;

namespace ThabeSoft.Strack.Serialization.Fit;

internal static class FitReader
{
    public static Task<Content> ReadAsync(
        Stream source,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Import(source), cancellationToken);
    }

    private static Content Import(Stream stream)
    {
        var decode = new Dynastream.Fit.Decode();
        decode.MesgEvent += (sender, e) =>
        {

        };

        decode.Read(stream);

        throw new NotImplementedException();
    }
}
