using System.Collections.Immutable;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.IGPSport.Models;
using ThabeSoft.Strack.Shared.Http;
using ThabeSoft.Strack.Sources.IGPSport;

namespace ThabeSoft.Strack.IGPSport;


internal sealed class IGPSportClient(HttpClient httpClient)
{
    private static IGPSportWebApiJsonContext JsonContext { get; } = IGPSportWebApiJsonContext.Default;

    /// <summary>
    /// 获取用户信息 GET: service/mobile/api/User/UserInfo
    /// </summary>
    public async Task<ApiResponse<UserData>> GetUserAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: "service/mobile/api/User/UserInfo",
             JsonContext.ApiResponseUserData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 获取活动列表 GET: service/web-gateway/web-analyze/activity/queryMyActivity/?pageNo=1&pageSize=10&reqType=0&sort=1&sortType=1
    /// </summary>
    /// <param name="query">查询参数</param>
    public async Task<ApiResponse<ActivitiesData>> GetActivitiesAsync(
        ActivitiesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"service/web-gateway/web-analyze/activity/queryMyActivity/?{query.ToQueryString()}",
             JsonContext.ApiResponseActivitiesData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 获取活动详情 GET: service/web-gateway/web-analyze/activity/queryActivityDetail/{activityId: long}
    /// </summary>
    /// <param name="activityId">查询参数</param>
    public async Task<ApiResponse<ActivityData>> GetActivityAsync(
        IGPSportActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"service/web-gateway/web-analyze/activity/queryActivityDetail/{activityId.Value}",
             JsonContext.ApiResponseActivityData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 获取活动记圈 GET: service/sportg/sporth/activity/queryActivityLapV2?activityId={id: long}
    /// </summary>
    /// <param name="activityId">查询参数</param>
    public async Task<ApiResponse<ImmutableArray<ActivityLapData>>> GetActivityLapAsync(
        IGPSportActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"service/sportg/sporth/activity/queryActivityLapV2?activityId={activityId.Value}",
             JsonContext.ApiResponseImmutableArrayActivityLapData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 活动 Fit 文件
    /// </summary>
    /// <param name="url">Fit文件地址</param>
    public Task<Stream> DownloadFitFileAsync(
        Uri url,
        CancellationToken cancellationToken = default)
    {
        return httpClient.GetStreamAsync(
           requestUri: url,
           cancellationToken: cancellationToken);
    }
}


[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UseStringEnumConverter = true
)]
[JsonSerializable(typeof(ApiResponse<UserData>))]
[JsonSerializable(typeof(ApiResponse<ActivitiesData>))]
[JsonSerializable(typeof(ApiResponse<ActivityData>))]
[JsonSerializable(typeof(ApiResponse<ImmutableArray<ActivityLapData>>))]
internal partial class IGPSportWebApiJsonContext : JsonSerializerContext;