using Microsoft.Extensions.DependencyInjection;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Contents.Queries;
using ThabeSoft.Strack.Sources.IGPSport;

namespace ThabeSoft.Strack.IGPSport;


internal sealed class IGPSportContentProvider(
        IGPSportClient client,
        IServiceProvider serviceProvider
    ) : IContentQueryHandler
{
    public bool CanHandle(IContentQuery location)
    {
        return location is IGPSportQuery;
    }

    public async Task<Content> HandleAsync(
        IContentQuery query,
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
        var fitQuery = new FitQuery()
        {
            Uri = activityResponse.Data.FitFileUrl,
            ActivityTitle = activityResponse.Data.Title,
            SourceInfo = new IGPSportSourceInfo()
            {
                ActivityId = activityResponse.Data.Id,
                UserId = activityResponse.Data.UserId
            }
        };

        var handler = serviceProvider
            .GetServices<IContentQueryHandler>()
            .FirstOrDefault(x => x.CanHandle(fitQuery))
            ?? throw new InvalidOperationException($"不支持查询的内容: {query}");

        return await handler.HandleAsync(fitQuery, cancellationToken);
    }
}