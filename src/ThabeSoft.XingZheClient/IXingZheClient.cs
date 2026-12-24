using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Http;
using ThabeSoft.XingZheClient.Http.Activities;

namespace ThabeSoft.XingZheClient;


public interface IXingZheClient
{
    /// <summary>
    /// 获取活动信息
    /// </summary>
    /// <param name="activityId">活动Id</param>
    Task<ActivityDetail> GetActivityAsync(
        long activityId,
        CancellationToken cancellationToken = default);
}

internal sealed class XingZheClient(IXingZheHttpClient httpClient) : IXingZheClient
{
    public async Task<ActivityDetail> GetActivityAsync(
        long activityId,
        CancellationToken cancellationToken = default)
    {
        // 详情
        var activityResult = await httpClient
            .GetActivityAsync(ActivityRequest.For(activityId), cancellationToken);
        activityResult.ThrowIfFailed();
        
        // 采样点 
        var result = await httpClient
            .GetActivitySamplesAsync(activityId, cancellationToken);
        result.ThrowIfFailed();

        return default!;
    }
}