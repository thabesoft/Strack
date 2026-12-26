using System.Text.Json.Serialization;

namespace ThabeSoft.Strack.XingZhe.Models;


/// <summary>
/// Api响应
/// </summary>
internal readonly struct ApiResponse
{
    [JsonPropertyName("code")]
    public required int Code { get; init; }

    [JsonPropertyName("msg")]
    public required string Message { get; init; }

    [JsonIgnore]
    public bool IsSuccess => IsSuccssCode(Code);


    public static bool IsSuccssCode(int code) => code is 0 or 200;
}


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
    public bool IsSuccess => ApiResponse.IsSuccssCode(Code);
}