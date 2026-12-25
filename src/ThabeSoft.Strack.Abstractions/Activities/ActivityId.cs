namespace ThabeSoft.Strack.Activities;

/// <summary>
/// 活动 Id
/// </summary>
public readonly record struct ActivityId
{
    private readonly Guid _value;
    private ActivityId(Guid value) => _value = value;

    public static ActivityId Create() => new(Guid.CreateVersion7());
    public static ActivityId From(string value)
    {
        if (!Guid.TryParse(value, null, out var guid))
            throw new ArgumentException("无效的活动Id");

        return new(guid);
    }



    public override string ToString() => $"ActivityId({_value})";
    public static implicit operator Guid(ActivityId id) => id._value;
}