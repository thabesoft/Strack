using ThabeSoft.Strack.Shared.Http;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.IGPSport.Models;


/// <summary>
/// 活动列表请求
/// </summary>
internal sealed record class ActivitiesQuery : IQueryParameters
{
    private const int DefaultPage = 0;
    private const int DefaultPageSize = 10;


    private ActivitiesQuery() { }
    public static ActivitiesQuery Create() => new()
    {
        Page = DefaultPage,
        PageSize = DefaultPageSize,
        Type = QueryBy.All,
        Order = OrderBy.Unkon,
        Sort = SortBy.Unkon,
    };


    /// <summary>
    /// 页码
    /// </summary>
    public required int Page
    {
        get; init => field = value
            .ThrowIfNegative("起始数量不可为负数");
    }
    /// <summary>
    /// 数量
    /// </summary>
    public required int PageSize
    {
        get; init => field = value
            .ThrowIfZeroNegative("获取数量不可为负数");
    }

    /// <summary>
    /// 查询类型
    /// </summary>
    public required QueryBy Type
    {
        get; init => field = value
            .ThrowIfNotDefined($"不支持的的查询类型: {value}");
    }
    /// <summary>
    /// 排序方式 - 按什么排：时间、距离等
    /// </summary>
    public required SortBy Sort
    {
        get; init => field = value
            .ThrowIfNotDefined($"不支持的的排序方式: {value}");
    }
    /// <summary>
    /// 排序类型 - 升序/降序
    /// </summary>
    public required OrderBy Order
    {
        get; init => field = value
            .ThrowIfNotDefined($"不支持的的排序类型: {value}");
    }


    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTimeOffset? BeginTime { get; init; }
    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTimeOffset? EndTime { get; init; }




    public IEnumerable<KeyValuePair<string, string>> ToQueryParameters()
    {
        yield return KeyValuePair.Create("pageNo", Page.ToString());
        yield return KeyValuePair.Create("pageSize", PageSize.ToString());

        yield return KeyValuePair.Create("reqType", ((int)Type).ToString());
        yield return KeyValuePair.Create("sort", ((int)Sort).ToString());
        yield return KeyValuePair.Create("sortType", ((int)Order).ToString());


        if (BeginTime.HasValue)
            yield return KeyValuePair.Create("beginTime", FormatTime(BeginTime.Value));

        if (EndTime.HasValue)
            yield return KeyValuePair.Create("endTime", FormatTime(EndTime.Value));


        static string FormatTime(DateTimeOffset time)
        {
            DateTimeOffset chinaTime = time.ToUniversalTime().ToOffset(TimeSpan.FromHours(8));
            return chinaTime.ToString("yyyy-MM-dd");
        }
    }


    /// <summary>
    /// 查询类型
    /// </summary>
    public enum QueryBy
    {
        /// <summary>
        /// 全部
        /// </summary>
        All,

        /// <summary>
        /// 骑行
        /// </summary>
        Biking = 1,

        /// <summary>
        /// 跑步
        /// </summary>
        Running = 2,

        /// <summary>
        /// 其他
        /// </summary>
        Other = 98,

        /// <summary>
        /// 收藏
        /// </summary>
        Favorite = 99
    }
    /// <summary>
    /// 排序方式
    /// </summary>
    public enum SortBy
    {
        Unkon = 1,
    }
    /// <summary>
    /// 排序类型
    /// </summary>
    public enum OrderBy
    {
        Unkon = 1,
    }
}