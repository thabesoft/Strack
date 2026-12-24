using System.Net.Http.Json;
using ThabeSoft.XingZheClient.Export;
using ThabeSoft.XingZheClient.Http.Account;
using ThabeSoft.XingZheClient.Http.Activities;
using ThabeSoft.XingZheClient.Http.Json;

namespace ThabeSoft.XingZheClient.Http;

public interface IXingZheHttpClient
{
    /// <summary>
    /// 发送验证码 POST: api/v1/mobile/send_sms/
    /// </summary>
    /// <param name="payload">请求参数</param>
    Task<ApiResponse> SendSmsCodeAsync(SendSmsCodeRequest payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// 用验证码登录 POST: api/v1/user/mobile/login/
    /// </summary>
    /// <param name="payload">请求参数</param>
    Task<ApiResponse<LoginResponse>> LoginBySmsCodeAsync(LoginBySmsCodeRequest payload, CancellationToken cancellationToken = default);


    /// <summary>
    /// 获取活动列表 GET: api/v1/pgworkout/?offset=0&limit=16&sport=&year=&month=
    /// </summary>
    /// <param name="query">查询参数</param>
    Task<ApiResponse<ActivitiesResponse>> GetActivitiesAsync(ActivitiesRequest query, CancellationToken cancellationToken = default);
    /// <summary>
    /// 获取活动详情 GET: api/v1/pgworkout/{activityId}/?segments=true&slopes=true&pois=true&laps=true
    /// </summary>
    Task<ApiResponse<ActivityResponse>> GetActivityAsync(ActivityRequest query, CancellationToken cancellationToken = default);
    /// <summary>
    /// 获取活动采样点 GET: api/v1/pgworkout/{activityId}/stream/
    /// </summary>
    /// <param name="activityId">活动Id</param>
    Task<ApiResponse<ActivitySamplesResponse>> GetActivitySamplesAsync(long activityId, CancellationToken cancellationToken = default);


    /// <summary>
    /// 下载活动Fit Get: api/v1/workout/{activityId}/fit/
    /// </summary>
    /// <param name="destination">保存到目标流</param>
    /// <param name="activityId">活动Id</param>
    Task DownloadActivityFitAsync(Stream destination, long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 下载活动Gpx Get: api/v1/workout/{activityId}/gpx/
    /// 行者官方 GPX 仅包含时间、经纬度等基础轨迹数据。
    /// 如需心率、踏频、功率等完整数据，请使用 <see cref="IActivityExporter"/> 系列导出本地生成的 GPX/TCX。
    /// </summary>
    /// <param name="destination">保存到目标流</param>
    /// <param name="activityId">活动Id</param>
    Task DownloadActivityGpxAsync(Stream destination, long activityId, CancellationToken cancellationToken = default);
}

internal sealed class XingZheHttpClient(HttpClient httpClient) : IXingZheHttpClient
{
    private static XingZheWebApiJsonContext JsonContext { get; } = XingZheWebApiJsonContext.Default;

    #region --账号--

    public async Task<ApiResponse> SendSmsCodeAsync(
        SendSmsCodeRequest payload,
        CancellationToken cancellationToken = default)
    {
        const string url = $"api/v1/mobile/send_sms/";

        using var response = await httpClient.PostAsJsonAsync(
              requestUri: url,
              value: payload,
              JsonContext.SendSmsCodeRequest,
              cancellationToken: cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync(
             jsonTypeInfo: JsonContext.ApiResponse,
             cancellationToken: cancellationToken);
    }
    public async Task<ApiResponse<LoginResponse>> LoginBySmsCodeAsync(
        LoginBySmsCodeRequest payload,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
             requestUri: $"api/v1/user/mobile/login/",
             value: payload,
             JsonContext.LoginBySmsCodeRequest,
             cancellationToken: cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync(
             jsonTypeInfo: JsonContext.ApiResponseLoginResponse,
             cancellationToken: cancellationToken);
    }

    #endregion

    #region --活动--

    public async Task<ApiResponse<ActivitiesResponse>> GetActivitiesAsync(
        ActivitiesRequest query,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"api/v1/pgworkout/?{query.ToQueryString()}",
             JsonContext.ApiResponseActivitiesResponse,
             cancellationToken: cancellationToken);
    }
    public async Task<ApiResponse<ActivityResponse>> GetActivityAsync(
        ActivityRequest query,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"api/v1/pgworkout/{query.ActivityId}/?{query.ToQueryString()}",
             JsonContext.ApiResponseActivityResponse,
             cancellationToken: cancellationToken);
    }
    public async Task<ApiResponse<ActivitySamplesResponse>> GetActivitySamplesAsync(
        long activityId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync(
             requestUri: $"api/v1/pgworkout/{activityId}/stream/",
             JsonContext.ApiResponseActivitySamplesResponse,
             cancellationToken: cancellationToken);
    }


    public async Task DownloadActivityFitAsync(
        Stream destination,
        long activityId,
        CancellationToken cancellationToken = default)
    {
        await using var stream = await httpClient.GetStreamAsync(
            requestUri: $"api/v1/workout/{activityId}/fit/",
            cancellationToken: cancellationToken);

        await stream.CopyToAsync(destination, cancellationToken);
    }
    public async Task DownloadActivityGpxAsync(
        Stream destination,
        long activityId,
        CancellationToken cancellationToken = default)
    {
        await using var stream = await httpClient.GetStreamAsync(
            requestUri: $"api/v1/workout/{activityId}/gpx/",
            cancellationToken: cancellationToken);

        await stream.CopyToAsync(destination, cancellationToken);
    }

    #endregion
}