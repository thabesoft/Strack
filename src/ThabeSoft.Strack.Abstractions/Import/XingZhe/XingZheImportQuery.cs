using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.Import.XingZhe;


public sealed record class XingZheImportQuery : IImportQuery
{
    public SourceType Source { get; } = SourceType.XingZhe;
    public required XingZheActivityId ActivityId { get; init; }


    public static XingZheImportQuery FromActivityId(long id) => new()
    {
        ActivityId = XingZheActivityId.From(id)
    };
    public static XingZheImportQuery FromActivityId(XingZheActivityId id) => new()
    {
        ActivityId = id
    };
}
