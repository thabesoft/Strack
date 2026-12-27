namespace ThabeSoft.Strack.Hashing;


public sealed record class Base64String
{
    private Base64String(string value) => Value = value;

    public static Base64String Create(Span<byte> data)
    {
        var base64 = Convert.ToBase64String(data);
        return new(base64);
    }

    public string Value { get; init; }

    public override string ToString() => $"Base64({Value})";
}