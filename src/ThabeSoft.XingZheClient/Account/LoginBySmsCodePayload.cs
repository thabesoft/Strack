using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Account;


/// <summary>
/// 验证码登录请求
/// </summary>
public sealed record class LoginBySmsCodePayload
{
    public static LoginBySmsCodePayload From(string phoneNumber, string smsCode)
    {
        return new()
        {
            PhoneNumber = phoneNumber,
            SmsCode = smsCode
        };
    }


    [JsonPropertyName("mobile")]
    public required string PhoneNumber
    {
        get; init => field = value
            .NotNullOrWhiteSpace("手机号不可为空或空白字符")
            .Trim();
    }

    [JsonPropertyName("code")]
    public required string SmsCode
    {
        get; init => field = value
            .NotNullOrWhiteSpace("验证码不可为空或空白字符")
            .Trim();
    }
}