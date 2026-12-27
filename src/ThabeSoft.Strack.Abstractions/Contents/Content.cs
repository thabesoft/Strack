using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Laps;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Contents;


public sealed record Content
{
    public required Source Source { get; init; }
    public required Activity Activity { get; init; }
    public ImmutableArray<Lap> Laps { get; init; } = [];
    public ImmutableArray<Sample> Samples { get; init; } = [];
}