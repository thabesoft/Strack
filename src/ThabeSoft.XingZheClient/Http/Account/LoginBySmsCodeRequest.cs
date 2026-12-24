using System.Text.Json.Serialization;

namespace ThabeSoft.XingZheClient.Http.Account;


/// <summary>
/// 验证码登录请求
/// </summary>
public readonly struct LoginBySmsCodeRequest
{
    public static LoginBySmsCodeRequest Create(string phoneNumber, string smsCode)
    {
        return new()
        {
            PhoneNumber = phoneNumber,
            SmsCode = smsCode
        };
    }


    [JsonPropertyName("mobile")]
    public required string PhoneNumber { get; init; }

    [JsonPropertyName("code")]
    public required string SmsCode { get; init; }
}