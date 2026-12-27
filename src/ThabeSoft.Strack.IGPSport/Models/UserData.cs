using System.Text.Json.Serialization;
using ThabeSoft.Strack.Shared.Json;
using ThabeSoft.Strack.Sources.IGPSport;

namespace ThabeSoft.Strack.IGPSport.Models;


internal sealed class UserData
{
    /// <summary>
    /// 用户 Id
    /// </summary>
    [JsonPropertyName("memberId")]
    [JsonConverter(typeof(IGPSportUserIdConverter))]
    public required IGPSportUserId Id { get; init; }

    /// <summary>
    /// 昵称
    /// </summary>
    [JsonPropertyName("nickName")]
    public required string NickName { get; init; }
}
