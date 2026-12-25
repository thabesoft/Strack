using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.XingZhe;


public sealed record class XingZheImportQuery : IImportQuery
{
    public SourceType Source { get; } = SourceType.XingZhe;
    public required XingZheActivityId ActivityId { get; init; }


    public static XingZheImportQuery FromActivityId(long id) => new()
    {
        ActivityId = XingZheActivityId.From(id)
    };
}
