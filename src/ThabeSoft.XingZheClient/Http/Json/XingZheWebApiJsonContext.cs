using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Http.Account;
using ThabeSoft.XingZheClient.Http.Activities;

namespace ThabeSoft.XingZheClient.Http.Json;


[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
// 结果
[JsonSerializable(typeof(ApiResponse))]

// 登录
[JsonSerializable(typeof(SendSmsCodeRequest))]
[JsonSerializable(typeof(LoginBySmsCodeRequest))]
[JsonSerializable(typeof(ApiResponse<LoginResponse>))]

// 活动
[JsonSerializable(typeof(ApiResponse<ActivitiesResponse>))]
[JsonSerializable(typeof(ApiResponse<ActivityResponse>))]
[JsonSerializable(typeof(ApiResponse<ActivitySamplesResponse>))]
internal partial class XingZheWebApiJsonContext : JsonSerializerContext;
