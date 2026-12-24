using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Activities;


public sealed class ActivitySample
{
    public required DateTimeOffset Timestamp { get; init; }
    public Speed? Speed { get; init; }
    public Length? Distance { get; init; }
    public GeoPosition? Position { get; init; }

    public Temperature? Temperature { get; init; }
    public Frequency? Heartrate { get; init; }
    public Frequency? Cadence { get; init; }


    public Power? Power { get; init; }
    public Percentage? RightBalance { get; init; }
    public Percentage? RightPedalSmoothness { get; init; }
    public Percentage? RightTorqueEffectiveness { get; init; }
    public Percentage? LeftBalance { get; init; }
    public Percentage? LeftPedalSmoothness { get; init; }
    public Percentage? LeftTorqueEffectiveness { get; init; }
}
