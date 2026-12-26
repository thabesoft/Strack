using System.Collections.Immutable;

namespace ThabeSoft.Strack.Import;


public sealed record ImportResult
{
    public required ImportedActivity Activity { get; init; }
    public ImmutableArray<ImportedSample> Samples { get; init; } = [];
    public ImmutableArray<ImportedLap> Laps { get; init; } = [];
}