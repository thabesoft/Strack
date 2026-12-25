using ThabeSoft.Strack.Primitives;

namespace ThabeSoft.Strack.Sources;


public enum SourceType
{
    XingZhe
}


public record class Source
{
    public required SourceId Id { get; init; }
    public required SourceType Type { get; init => field = value.Defined(); }
}