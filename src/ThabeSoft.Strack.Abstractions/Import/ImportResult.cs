using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Laps;
using ThabeSoft.Strack.Samples;

namespace ThabeSoft.Strack.Import;


public sealed record ImportResult
{
    public required Activity Activity { get; init; }
    public ImmutableArray<Sample> Samples { get; init; } = [];
    public ImmutableArray<Lap> Laps { get; init; } = [];
}