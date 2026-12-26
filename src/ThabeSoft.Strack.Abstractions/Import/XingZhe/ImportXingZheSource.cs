using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.Import.XingZhe;

public sealed record class ImportXingZheSource : IImportSource
{
    public required XingZheUserId UserId { get; init; }
    public required XingZheActivityId ActivityId { get; init; }
}
