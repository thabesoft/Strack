using System.Text.Json.Serialization;

namespace ThabeSoft.XingZheClient.Http.Account;


/// <summary>
/// 登录响应
/// </summary>
public readonly struct LoginResponse
{
    [JsonPropertyName("enuid")]
    public required string Enuid { get; init; }

    [JsonPropertyName("userid")]
    public required int UserId { get; init; }

    [JsonPropertyName("username")]
    public required string Username { get; init; }
}