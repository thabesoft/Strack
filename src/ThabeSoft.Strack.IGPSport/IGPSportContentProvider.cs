using Microsoft.Extensions.DependencyInjection;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.IGPSport;
using ThabeSoft.Strack.Shared.Extensions;
using ThabeSoft.Strack.Sources.Infos;

namespace ThabeSoft.Strack.IGPSport;


internal sealed class IGPSportContentProvider(
        IGPSportClient client,
        IServiceProvider serviceProvider
    ) : IContentProvider
{
    public bool CanHandle(IQuery location)
    {
        return location is IGPSportQuery;
    }

    public async Task<Content> GetAsync(
        IQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is not IGPSportQuery iGPSportQuery)
            throw new NotSupportedException($"不支持的查询参数: {query}");

        // 请求活动信息
        var activityResponse = await client
            .GetActivityAsync(iGPSportQuery.ActivityId, cancellationToken);
        if (!activityResponse.IsSuccess)
            throw new InvalidProgramException($"迹驰活动信息请求失败: {activityResponse.Message}");

        // 导入Fit
        var fitSourceLocation = new FitQuery()
        {
            Uri = activityResponse.Data.FitFileUrl,
            ActivityTitle = activityResponse.Data.Title,
            SourceInfo = new IGPSportSourceInfo()
            {
                ActivityId = activityResponse.Data.Id,
                UserId = activityResponse.Data.UserId
            }
        };
        return await serviceProvider
            .GetServices<IContentProvider>()
            .GetAsync(query, cancellationToken);
    }
}