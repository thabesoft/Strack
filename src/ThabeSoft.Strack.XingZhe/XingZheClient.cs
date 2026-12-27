using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Strack.Shared.Http;
using ThabeSoft.Strack.Sources.XingZhe;
using ThabeSoft.Strack.XingZhe.Models;

namespace ThabeSoft.Strack.XingZhe;


internal sealed class XingZheClient(HttpClient httpClient)
{
    private static XingZheWebApiJsonContext JsonContext { get; } = XingZheWebApiJsonContext.Default;


    /// <summary>
    /// 获取活动列表 GET: api/v1/pgworkout/?offset={0:int}&amp;limit={16:int}&amp;sport={Type?}&amp;year={int?}&amp;month={int?}
    /// </summary>
    /// <param name="query">查询参数</param>
    public async Task<ApiResponse<ActivitiesData>> GetActivitiesAsync(
        ActivitiesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"api/v1/pgworkout/?{query.ToQueryString()}",
             JsonContext.ApiResponseActivitiesData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 获取活动详情 GET: api/v1/pgworkout/{activityId:long}/?segments={bool}&amp;slopes={bool}&amp;pois={bool}&amp;laps={bool}
    /// </summary>
    public async Task<ApiResponse<ActivityData>> GetActivityAsync(
        ActivityQuery query,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"api/v1/pgworkout/{query.ActivityId}/?{query.ToQueryString()}",
             JsonContext.ApiResponseActivityData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 获取活动采样点 GET: api/v1/pgworkout/{activityId}/stream/
    /// </summary>
    /// <param name="activityId">活动Id</param>
    public async Task<ApiResponse<ActivitySamplesData>> GetActivitySamplesAsync(
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"api/v1/pgworkout/{activityId.Value}/stream/",
             JsonContext.ApiResponseActivitySamplesData,
             cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 下载活动Fit Get: api/v1/workout/{activityId:long}/fit/
    /// </summary>
    /// <param name="destination">保存到目标流</param>
    /// <param name="activityId">活动Id</param>
    public async Task DownloadActivityFitAsync(
        Stream destination,
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        await using var stream = await httpClient.GetStreamAsync(
            requestUri: $"api/v1/workout/{activityId.Value}/fit/",
            cancellationToken: cancellationToken);

        await stream.CopyToAsync(destination, cancellationToken);
    }

    /// <summary>
    /// 下载活动Gpx Get: api/v1/workout/{activityId:long}/gpx/
    /// </summary>
    /// <param name="destination">保存到目标流</param>
    /// <param name="activityId">活动Id</param>
    public async Task DownloadActivityGpxAsync(
        Stream destination,
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        await using var stream = await httpClient.GetStreamAsync(
            requestUri: $"api/v1/workout/{activityId.Value}/gpx/",
            cancellationToken: cancellationToken);

        await stream.CopyToAsync(destination, cancellationToken);
    }
}


[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UseStringEnumConverter = true
)]
[JsonSerializable(typeof(ApiResponse<ActivitiesData>))]
[JsonSerializable(typeof(ApiResponse<ActivityData>))]
[JsonSerializable(typeof(ApiResponse<ActivitySamplesData>))]
internal partial class XingZheWebApiJsonContext : JsonSerializerContext;