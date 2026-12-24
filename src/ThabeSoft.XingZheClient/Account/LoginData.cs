using System.Text.Json.Serialization;

namespace ThabeSoft.XingZheClient.Account;


/// <summary>
/// 登录响应
/// </summary>
public sealed record class LoginData
{
    [JsonPropertyName("enuid")]
    public required string Enuid { get; init; }

    [JsonPropertyName("userid")]
    public required int UserId { get; init; }

    [JsonPropertyName("username")]
    public required string Username { get; init; }
}