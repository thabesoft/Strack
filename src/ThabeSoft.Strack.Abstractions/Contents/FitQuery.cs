using ThabeSoft.Strack.Sources.Infos;

namespace ThabeSoft.Strack.Contents;


public sealed record class FitQuery : IQuery
{
    public required Uri Uri
    {
        get;
        init
        {
            if (value.Scheme == Uri.UriSchemeHttp || value.Scheme == Uri.UriSchemeHttps || value.IsFile)
                field = value;

            throw new ArgumentException($"无效的网址: {value}", nameof(value));
        }
    }

    public required SourceInfo SourceInfo
    {
        get; init => field = value
            .ThrowIfNull("来源信息不可为空");
    }

    public required string ActivityTitle { get; init; }
}