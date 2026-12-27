using ThabeSoft.Strack.Sources.Infos;

namespace ThabeSoft.Strack.Sources;


public record class Source
{
    private Source(SourceId id) => Id = id;
    public static Source CreateTemplate(SourceInfo info)
    {
        return new(default(SourceId))
        {
            Info = info
        };
    }
    public static Source Create(SourceId id, SourceInfo info)
    {
        return new(id)
        {
            Info = info
        };
    }

    public SourceId Id { get; }
    public required SourceInfo Info { get; init; }
}