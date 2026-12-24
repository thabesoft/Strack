using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Account;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Http;

namespace ThabeSoft.XingZheClient.Json;


[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UseStringEnumConverter = true
)]
// 结果
[JsonSerializable(typeof(ApiResponse))]

// 登录
[JsonSerializable(typeof(SendSmsCodePayload))]
[JsonSerializable(typeof(LoginBySmsCodePayload))]
[JsonSerializable(typeof(ApiResponse<LoginData>))]

// 活动
[JsonSerializable(typeof(ApiResponse<ActivitiesData>))]
[JsonSerializable(typeof(ApiResponse<ActivityData>))]
[JsonSerializable(typeof(ApiResponse<ActivitySamplesData>))]
internal partial class XingZheWebApiJsonContext : JsonSerializerContext;