using ThabeSoft.Strack.Internals;

namespace ThabeSoft.Strack.Sources;

public record class Source
{
    public required SourceId Id { get; init; }
    public required SourceType Type { get; init => field = value.Defined(); }
}