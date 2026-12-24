using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Account;


/// <summary>
/// 发送验证码请求
/// </summary>
public sealed record class SendSmsCodePayload
{
    public const string DefaultScenario = "xingzhe_app_login";

    public static SendSmsCodePayload From(string phoneNumber) =>
        new() { PhoneNumber = phoneNumber };


    [JsonPropertyName("mobile")]
    public required string PhoneNumber
    {
        get; init => field = value
            .NotNullOrWhiteSpace("手机号不可为空或白字符")
            .Trim();
    }

    [JsonPropertyName("biz_type")]
    public string Scenario
    {
        get; init => field = value
            .NotNullOrWhiteSpace("验证码使用场景不可为空或空白字符")
            .Trim();

    } = DefaultScenario;
}