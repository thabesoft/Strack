namespace ThabeSoft.Strack.Laps;


/// <summary>
/// 圈 Id
/// </summary>
public readonly record struct LapId
{
    private readonly Guid _value;
    private LapId(Guid value) => _value = value;

    public static LapId Create() => new(Guid.CreateVersion7());
    public static LapId From(string value)
    {
        if (!Guid.TryParse(value, null, out var guid))
            throw new ArgumentException("无效的圈Id");

        return new(guid);
    }



    public override string ToString() => $"LapId({_value})";
    public static implicit operator Guid(LapId id) => id._value;
}