using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.XingZhe;

namespace ThabeSoft.Strack.Contents;


public sealed record class XingZheQuery : IQuery
{
    public SourceType Source { get; } = SourceType.XingZhe;
    public required XingZheActivityId ActivityId { get; init; }


    public static XingZheQuery FromActivityId(long id) => new()
    {
        ActivityId = XingZheActivityId.From(id)
    };
    public static XingZheQuery FromActivityId(XingZheActivityId id) => new()
    {
        ActivityId = id
    };
}
