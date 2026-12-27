using ThabeSoft.Strack.IGPSport;

namespace ThabeSoft.Strack.Contents;


public sealed record class IGPSportQuery : IQuery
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
