using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Json.Converters;
using ThabeSoft.XingZheClient.Users;

namespace ThabeSoft.XingZheClient.Account;


/// <summary>
/// 登录响应
/// </summary>
public sealed record class LoginData
{
    [JsonPropertyName("enuid")]
    public required string Enuid { get; init; }

    [JsonPropertyName("userid")]
    [JsonConverter(typeof(UserIdConverter))]
    public required UserId UserId { get; init; }

    [JsonPropertyName("username")]
    public required string Username { get; init; }
}