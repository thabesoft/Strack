namespace ThabeSoft.Strack.Sources;

/// <summary>
/// 活动 Id
/// </summary>
public readonly record struct SourceId
{
    private readonly Guid _value;
    private SourceId(Guid value) => _value = value;

    public static SourceId Create() => new(Guid.CreateVersion7());
    public static SourceId From(string value)
    {
        if (!Guid.TryParse(value, null, out var guid))
            throw new ArgumentException("无效的来源Id");

        return new(guid);
    }



    public override string ToString() => $"SourceId({_value})";
    public static implicit operator Guid(SourceId id) => id._value;
}