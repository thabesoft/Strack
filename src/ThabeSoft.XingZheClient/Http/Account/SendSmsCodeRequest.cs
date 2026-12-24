using System.Text.Json.Serialization;

namespace ThabeSoft.XingZheClient.Http.Account;


/// <summary>
/// 发送验证码请求
/// </summary>
public readonly struct SendSmsCodeRequest
{
    public static SendSmsCodeRequest Create(string phoneNumber)
    {
        return new()
        {
            PhoneNumber = phoneNumber,
            BizType = "xingzhe_app_login"
        };
    }


    [JsonPropertyName("mobile")]
    public required string PhoneNumber { get; init; }

    [JsonPropertyName("biz_type")]
    public required string BizType { get; init; }
}