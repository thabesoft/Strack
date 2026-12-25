namespace ThabeSoft.Strack.Samples;

/// <summary>
/// 活动 Id
/// </summary>
public readonly record struct SampleId
{
    private readonly Guid _value;
    private SampleId(Guid value) => _value = value;

    public static SampleId Create() => new(Guid.CreateVersion7());
    public static SampleId From(string value)
    {
        if (!Guid.TryParse(value, null, out var guid))
            throw new ArgumentException("无效的采样Id");

        return new(guid);
    }



    public override string ToString() => $"SampleId({_value})";
    public static implicit operator Guid(SampleId id) => id._value;
}