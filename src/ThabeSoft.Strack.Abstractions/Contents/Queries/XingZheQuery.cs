using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.Contents.Queries;


public sealed record class XingZheQuery : IContentQuery
{
    public SourceType Source { get; } = SourceType.XingZhe;
    public required XingZheActivityId ActivityId { get; init; }


    public static XingZheQuery From(long id) => new()
    {
        ActivityId = XingZheActivityId.From(id)
    };
    public static XingZheQuery From(XingZheActivityId id) => new()
    {
        ActivityId = id
    };
}
