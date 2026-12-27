using ThabeSoft.Strack.Sources.IGPSport;

namespace ThabeSoft.Strack.Contents.Queries;


public sealed record class IGPSportQuery : IContentQuery
{
    public required IGPSportActivityId ActivityId { get; init; }


    public static IGPSportQuery From(long id) => new()
    {
        ActivityId = IGPSportActivityId.From(id)
    };
    public static IGPSportQuery From(IGPSportActivityId id) => new()
    {
        ActivityId = id
    };
}
