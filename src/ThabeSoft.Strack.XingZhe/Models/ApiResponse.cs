using System.Text.Json.Serialization;

namespace ThabeSoft.Strack.XingZhe.Models;


/// <summary>
/// Api响应
/// </summary>
internal readonly struct ApiResponse<T>
{
    [JsonPropertyName("code")]
    public required int Code { get; init; }

    [JsonPropertyName("msg")]
    public required string Message { get; init; }

    [JsonPropertyName("data")]
    public required T Data { get; init; }

    [JsonIgnore]
    public bool IsSuccess => Code is 0 or 200;
}