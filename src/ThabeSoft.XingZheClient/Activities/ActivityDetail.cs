using System.Collections.Immutable;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Activities;


public sealed record class ActivityDetail
{
    public required long Id { get; init; }
    public required Guid Uuid { get; init; }

    /// <summary> 标题 </summary>
    public required string Title { get; init; }

    /// <summary> 运动类型 </summary>
    public required ActivityType SportType { get; init; }

    /// <summary> 开始时间 </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary> 结束时间 </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary> 总时长（从开始到结束） </summary>
    public required TimeSpan Duration { get; init; }

    /// <summary> 总距离 </summary>
    public required Length Distance { get; init; }

    /// <summary> 平均速度 </summary>
    public required Speed AvgSpeed { get; init; }

    /// <summary> 最大速度 </summary>
    public required Speed MaxSpeed { get; init; }

    /// <summary> 累计爬升 </summary>
    public required Length ElevationGain { get; init; }

    /// <summary> 累计下降 </summary>
    public required Length ElevationLoss { get; init; }

    /// <summary> 采样点数量 </summary>
    public required int PointCount { get; init; }

    /// <summary> 平均海拔 </summary>
    public Length? AvgAltitude { get; init; }

    /// <summary> 最大海拔 </summary>
    public Length? MaxAltitude { get; init; }

    /// <summary> 最小海拔 </summary>
    public Length? MinAltitude { get; init; }

    /// <summary> 平均心率 </summary>
    public Frequency? AvgHeartrate { get; init; }

    /// <summary> 最大心率 </summary>
    public Frequency? MaxHeartrate { get; init; }

    /// <summary> 平均踏频 </summary>
    public Frequency? AvgCadence { get; init; }

    /// <summary> 最大踏频 </summary>
    public Frequency? MaxCadence { get; init; }

    /// <summary> 平均功率 </summary>
    public Power? AvgPower { get; init; }

    /// <summary> 最大功率 </summary>
    public Power? MaxPower { get; init; }

    /// <summary> 评分 </summary>
    public string? Rating { get; init; }

    /// <summary> 描述 </summary>
    public string? Description { get; init; }

    /// <summary> 缩略图 </summary>
    public string? Thumbnail { get; init; }

    /// <summary> 上传时间 </summary>
    public DateTimeOffset? UploadTime { get; init; }

    /// <summary> 消耗卡路里（原始值，单位待确认） </summary>
    public Energy? Calories { get; init; }

    /// <summary> 城市 ID 列表 </summary>
    public ImmutableArray<int> CityIds { get; init; } = [];

    /// <summary> 用户/作者信息 </summary>
    public required ActivityAuthor Author { get; init; }

    /// <summary> 坡度分段 </summary>
    public ImmutableArray<ActivitySlope> Slopes { get; init; } = [];

    /// <summary> 路段 </summary>
    public ImmutableArray<ActivitySegment> Segments { get; init; } = [];

    /// <summary> 圈信息 </summary>
    public ImmutableArray<ActivityLap> Laps { get; init; } = [];

    /// <summary> 兴趣点 </summary>
    public ImmutableArray<ActivityPoi> Pois { get; init; } = [];

    /// <summary> 设备信息 </summary>
    public ActivityDevice? Device { get; init; }

    /// <summary> 天气 </summary>
    public ActivityWeather? Weather { get; init; }

    /// <summary> 坡度统计 </summary>
    public ActivityGradeSummary? GradeSummary { get; init; }



    /// <summary> 活动作者/用户信息 </summary>
    public sealed record class ActivityAuthor
    {
        /// <summary> 用户 ID </summary>
        public required long UserId { get; init; }

        /// <summary> 用户名 </summary>
        public required string Username { get; init; }

        /// <summary> 头像地址 </summary>
        public string? Avatar { get; init; }

        /// <summary> 用户等级 </summary>
        public int? Level { get; init; }

        /// <summary> 所属主车队 </summary>
        public string? MainTeam { get; init; }

        /// <summary> 是否为 Pro 用户 </summary>
        public bool? IsPro { get; init; }

        /// <summary> Pro 名称 </summary>
        public string? ProName { get; init; }

        /// <summary> 功能阈值功率（FTP），单位瓦 </summary>
        public Power? Ftp { get; init; }

        /// <summary> 乳酸阈值心率（LTHR） </summary>
        public Frequency? Lthr { get; init; }

        /// <summary> 最大心率 </summary>
        public Frequency? MaxHeartRate { get; init; }

        /// <summary> 体重，单位千克 </summary>
        public Mass? Weight { get; init; }
    }

    /// <summary> 坡度分段信息 </summary>
    public sealed record class ActivitySlope
    {
        /// <summary> 坡度分段序号 </summary>
        public required int Index { get; init; }

        /// <summary> 坡度评分 </summary>
        public required double Score { get; init; }

        /// <summary> 坡度等级 </summary>
        public int? Level { get; init; }

        /// <summary> 坡度分类 </summary>
        public string? Category { get; init; }

        /// <summary> 分段距离 </summary>
        public required Length Distance { get; init; }

        /// <summary> 分段累计爬升 </summary>
        public required Length ElevationGain { get; init; }

        /// <summary> 起始采样点索引 </summary>
        public required int StartIndex { get; init; }

        /// <summary> 结束采样点索引 </summary>
        public required int EndIndex { get; init; }

        /// <summary> 起始海拔 </summary>
        public Length? StartAltitude { get; init; }

        /// <summary> 结束海拔 </summary>
        public Length? EndAltitude { get; init; }

        /// <summary> 平均坡度（比例值，如 0.06 表示 6%） </summary>
        public double? AvgGrade { get; init; }

        /// <summary> 最大坡度（比例值） </summary>
        public double? MaxGrade { get; init; }

        /// <summary> 预估/记录时长 </summary>
        public TimeSpan? Duration { get; init; }

        /// <summary> 平均爬升速度 VAM </summary>
        public double? Vam { get; init; }

        /// <summary> 平均速度 </summary>
        public Speed? AvgSpeed { get; init; }

        /// <summary> 最大速度 </summary>
        public Speed? MaxSpeed { get; init; }

        /// <summary> 平均踏频 </summary>
        public Frequency? AvgCadence { get; init; }

        /// <summary> 最大踏频 </summary>
        public Frequency? MaxCadence { get; init; }

        /// <summary> 平均心率 </summary>
        public Frequency? AvgHeartrate { get; init; }

        /// <summary> 最大心率 </summary>
        public Frequency? MaxHeartrate { get; init; }

        /// <summary> 平均功率 </summary>
        public Power? AvgPower { get; init; }

        /// <summary> 最大功率 </summary>
        public Power? MaxPower { get; init; }

        /// <summary> 起始累计距离 </summary>
        public required Length StartDistance { get; init; }

        /// <summary> 结束累计距离 </summary>
        public required Length EndDistance { get; init; }

        /// <summary> 开始时间 </summary>
        public required DateTimeOffset StartTime { get; init; }

        /// <summary> 结束时间 </summary>
        public required DateTimeOffset EndTime { get; init; }

        /// <summary> 起点坐标 </summary>
        public required GeoPoint StartLocation { get; init; }

        /// <summary> 终点坐标 </summary>
        public required GeoPoint EndLocation { get; init; }
    }

    /// <summary> 路段信息 </summary>
    public sealed record class ActivitySegment
    {
        /// <summary> 路段 ID </summary>
        public required long Id { get; init; }

        /// <summary> 路段标题 </summary>
        public required string Title { get; init; }

        /// <summary> 所属活动 ID </summary>
        public required long WorkoutId { get; init; }

        /// <summary> 所属路书 ID </summary>
        public required long LushuId { get; init; }

        /// <summary> 路段耗时 </summary>
        public required TimeSpan Duration { get; init; }

        /// <summary> 起始采样点索引 </summary>
        public required int Start { get; init; }

        /// <summary> 结束采样点索引 </summary>
        public required int End { get; init; }

        /// <summary> 路段排名 </summary>
        public required int Rank { get; init; }

        /// <summary> 是否个人最佳（PB） </summary>
        public required bool IsPersonalBest { get; init; }
    }

    /// <summary> 圈信息（待补充字段） </summary>
    public sealed record class ActivityLap
    {
    }

    /// <summary> 兴趣点（待补充字段） </summary>
    public sealed record class ActivityPoi
    {
    }

    /// <summary> 设备信息 </summary>
    public sealed record class ActivityDevice
    {
        /// <summary> 产品名称 </summary>
        public string? ProductName { get; init; }

        /// <summary> 设备厂商 </summary>
        public string? Manufacturer { get; init; }

        /// <summary> 设备名称 </summary>
        public string? Name { get; init; }

        /// <summary> 设备中文名称 </summary>
        public string? NameCn { get; init; }

        /// <summary> 供应商/品牌 </summary>
        public string? Vendor { get; init; }

        /// <summary> 数据来源/采集端 </summary>
        public string? Source { get; init; }
    }

    /// <summary> 天气信息 </summary>
    public sealed record class ActivityWeather
    {
        /// <summary> 最低温度 </summary>
        public Temperature? MinTemperature { get; init; }

        /// <summary> 平均温度 </summary>
        public Temperature? AvgTemperature { get; init; }

        /// <summary> 最高温度 </summary>
        public Temperature? MaxTemperature { get; init; }
    }

    /// <summary> 坡度统计摘要 </summary>
    public sealed record class ActivityGradeSummary
    {
        /// <summary> 下坡距离 </summary>
        public required Length DownDistance { get; init; }

        /// <summary> 下坡时长 </summary>
        public required TimeSpan DownDuration { get; init; }

        /// <summary> 平路距离 </summary>
        public required Length FlatDistance { get; init; }

        /// <summary> 平路时长 </summary>
        public required TimeSpan FlatDuration { get; init; }

        /// <summary> 上坡距离 </summary>
        public required Length UpDistance { get; init; }

        /// <summary> 上坡时长 </summary>
        public required TimeSpan UpDuration { get; init; }

        /// <summary> 平均爬升速度 VAM </summary>
        public Speed? Vam { get; init; }
    }
}