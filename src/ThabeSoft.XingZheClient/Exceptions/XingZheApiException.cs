namespace ThabeSoft.XingZheClient.Exceptions;


public sealed class XingZheApiException(
        int code,
        string? message
    ) : XingZheException(message ?? $"XingZhe API error: {code}")
{
    public int Code { get; } = code;
    public string? ErrorMessage { get; } = message;
}