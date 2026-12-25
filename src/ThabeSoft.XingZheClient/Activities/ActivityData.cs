using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.Primitives.Units;
using ThabeSoft.XingZheClient.Json.Converters;
using ThabeSoft.XingZheClient.Medals;
using ThabeSoft.XingZheClient.Routes;
using ThabeSoft.XingZheClient.Segments;
using ThabeSoft.XingZheClient.Users;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动响应
/// </summary>
public sealed record class ActivityData
{
    /// <summary>
    /// 详情
    /// </summary>
    [JsonPropertyName("workout")]
    public required InfoData Info { get; init; }

    /// <summary>
    /// 用户
    /// </summary>
    [JsonPropertyName("user")]
    public required UserData User { get; init; }

    /// <summary>
    /// 路段(赛段)
    /// </summary>
    [JsonPropertyName("segments")]
    public IReadOnlyList<SegmentData>? Segments { get; init; }



    /// <summary>
    /// 坡度
    /// </summary>
    [JsonPropertyName("slopes")]
    internal IReadOnlyList<JsonElement>? Slopes { get; init; }
    /// <summary>
    /// 圈
    /// </summary>
    [JsonPropertyName("laps")]
    internal IReadOnlyList<JsonElement>? Laps { get; init; }
    /// <summary>
    /// 不确定
    /// </summary>
    [JsonPropertyName("pois")]
    internal IReadOnlyList<JsonElement>? Pois { get; init; }


    /// <summary>
    /// 活动信息
    /// </summary>
    public sealed record class InfoData
    {
        /// <summary>
        /// 活动 Id
        /// </summary>
        [JsonPropertyName("id")]
        [JsonConverter(typeof(ActivityIdConverter))]
        public required ActivityId Id { get; init; }

        /// <summary>
        /// 活动 Guid
        /// </summary>
        [JsonPropertyName("uuid")]
        public required Guid Uuid { get; init; }

        /// <summary>
        /// 标题
        /// </summary>
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        /// <summary>
        /// 活动类型
        /// </summary>
        [JsonPropertyName("sport")]
        public required ActivityType Type { get; init; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [JsonPropertyName("start_time")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTimeOffset StartTime { get; init; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [JsonPropertyName("end_time")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTimeOffset EndTime { get; init; }

        /// <summary>
        /// 上传时间
        /// </summary>
        [JsonPropertyName("upload_time")]
        [JsonConverter(typeof(AsiaShanghaiToDateTimeOffsetConverter))]
        public required DateTimeOffset UploadTime { get; init; }

        /// <summary>
        /// 采样点数量
        /// </summary>
        [JsonPropertyName("point_counts")]
        public int SamplesCounts { get; init; }

        /// <summary>
        /// 持续时间
        /// </summary>
        [JsonPropertyName("duration")]
        [JsonConverter(typeof(SecondsConverter))]
        public required TimeSpan Duration { get; init; }

        /// <summary>
        /// 持续距离 
        /// </summary>
        [JsonPropertyName("distance")]
        [JsonConverter(typeof(MetersConverter))]
        public required Length Distance { get; init; }

        /// <summary>
        /// 卡路里
        /// </summary>
        [JsonPropertyName("calories")]
        [JsonConverter(typeof(CaloriesConverter))]
        public required Energy Calories { get; init; }


       

        /// <summary>
        /// 缩略图
        /// </summary>
        [JsonPropertyName("thumbnail")]
        [JsonConverter(typeof(UrlToUriConverter))]
        public required Uri Thumbnail { get; init; }

        /// <summary>
        /// 是否是合并的活动记录
        /// </summary>
        [JsonPropertyName("is_merge")]
        public bool IsMerge { get; init; }

        /// <summary>
        /// 是否有 Fit 文件
        /// </summary>
        [JsonPropertyName("is_fit")]
        public bool HasFitFile { get; init; }

        /// <summary>
        /// 活动来源
        /// </summary>
        [JsonPropertyName("source")]
        public string? Source { get; init; }

        /// <summary>
        /// 坡度信息
        /// </summary>
        [JsonPropertyName("grade_data")]
        public GradeData? Grade { get; init; }

        /// <summary>
        /// 途径城市
        /// </summary>
        [JsonPropertyName("cities")]
        public CitiesData? ViaCities { get; init; }

        /// <summary>
        /// 天气
        /// </summary>
        [JsonPropertyName("weather")]
        public WeatherData? Weather { get; init; }

        /// <summary>
        /// 设备信息
        /// </summary>
        [JsonPropertyName("equipment_info")]
        public ImmutableArray<EquipmentData> EquipmentInfo { get; init; } = [];


        #region --用户--

        /// <summary> 用户 Id </summary>
        [JsonPropertyName("user")]
        [JsonConverter(typeof(UserIdConverter))]
        public UserId UserId { get; init; }

        /// <summary>
        /// 运动员最大心率
        /// </summary>
        [JsonPropertyName("hr_max")]
        public double UserMaxHeartRate { get; init; }

        /// <summary>
        /// 运动员阈值心率
        /// </summary>
        [JsonPropertyName("hr_threshold")]
        public double UserThresholdHeartRate { get; init; }

        #endregion

        #region --社交信息--

        /// <summary>
        /// 行者热度
        /// </summary>
        [JsonPropertyName("credits")]
        public double Credits { get; init; }

        /// <summary>
        /// 点赞数量
        /// </summary>
        [JsonPropertyName("like_count")]
        public int LikeCount { get; init; }

        /// <summary>
        /// 评论数量
        /// </summary>
        [JsonPropertyName("comment_count")]
        public int CommentCount { get; init; }


        #endregion


        


        #region --高度&坡度--

        /// <summary>
        /// 爬升高度
        /// </summary>
        [JsonPropertyName("elevation_gain")]
        [JsonConverter(typeof(MetersConverter))]
        public Length ElevationGain { get; init; }

        /// <summary>
        /// 下降高度
        /// </summary>
        [JsonPropertyName("elevation_loss")]
        [JsonConverter(typeof(MetersConverter))]
        public Length ElevationLoss { get; init; }


        /// <summary>
        /// 最小坡度
        /// </summary>
        [JsonPropertyName("min_grade")]
        [JsonConverter(typeof(GradePercentageConverter))]
        public Grade MinGrade { get; init; }

        /// <summary>
        /// 最大坡度
        /// </summary>
        [JsonPropertyName("max_grade")]
        [JsonConverter(typeof(GradePercentageConverter))]
        public Grade MaxGrade { get; init; }

        /// <summary>
        /// 平均坡度
        /// </summary>
        [JsonPropertyName("avg_grade")]
        [JsonConverter(typeof(GradePercentageConverter))]
        public Grade AvgGrade { get; init; }

        #endregion

        #region --踏频&心率&速度--

        /// <summary>
        /// 最大踏频
        /// </summary>
        [JsonPropertyName("max_cadence")]
        [JsonConverter(typeof(BeatsPerMinuteConverter))]
        public Frequency MaxCadence { get; init; }

        /// <summary>
        /// 平均踏频
        /// </summary>
        [JsonPropertyName("avg_cadence")]
        [JsonConverter(typeof(BeatsPerMinuteConverter))]
        public Frequency AvgCadence { get; init; }


        /// <summary>
        /// 最大心率
        /// </summary>
        [JsonPropertyName("max_heartrate")]
        [JsonConverter(typeof(BeatsPerMinuteConverter))]
        public Frequency MaxHeartrate { get; init; }

        /// <summary>
        /// 平均心率
        /// </summary>
        [JsonPropertyName("avg_heartrate")]
        [JsonConverter(typeof(BeatsPerMinuteConverter))]
        public Frequency AvgHeartrate { get; init; }


        /// <summary>
        /// 平均速度
        /// </summary>
        [JsonPropertyName("avg_speed")]
        [JsonConverter(typeof(KilometersPerHourConverter))]
        public required Speed AvgSpeed { get; init; }

        /// <summary>
        /// 最快速度
        /// </summary>
        [JsonPropertyName("max_speed")]
        [JsonConverter(typeof(KilometersPerHourConverter))]
        public required Speed MaxSpeed { get; init; }


        #endregion

        #region --功率--

        /// <summary>
        /// 阈值功率
        /// </summary>
        [JsonPropertyName("power_ftp")]
        [JsonConverter(typeof(WattsConverter))]
        public Power Ftp { get; init; }

        /// <summary>
        /// 最大功率
        /// </summary>
        [JsonPropertyName("power_max")]
        [JsonConverter(typeof(WattsConverter))]
        public Power MaxPower { get; init; }

        /// <summary>
        /// 平均功率
        /// </summary>
        [JsonPropertyName("power_avg")]
        [JsonConverter(typeof(WattsConverter))]
        public Power AvgPower { get; init; }

        /// <summary>
        /// 标准化功率
        /// </summary>
        [JsonPropertyName("power_np")]
        [JsonConverter(typeof(WattsConverter))]
        public Power Np { get; init; }

        /// <summary>
        /// 训练压力评分
        /// </summary>
        [JsonPropertyName("power_tss")]
        public double Tss { get; init; }

        /// <summary>
        /// 强度系数
        /// </summary>
        [JsonPropertyName("power_if")]
        public double PowerIf { get; init; }

        /// <summary>
        /// 变异性指数
        /// </summary>
        [JsonPropertyName("power_vi")]
        public double PowerVi { get; init; }


        /// <summary>
        /// 左侧平衡占比
        /// </summary>
        [JsonPropertyName("left_balance")]
        [JsonConverter(typeof(PercentageConverter))]
        public Percentage LeftBalance { get; init; }

        /// <summary>
        /// 左侧平均踩踏平滑度
        /// </summary>
        [JsonPropertyName("avg_left_pedal_smoothness")]
        [JsonConverter(typeof(PercentageConverter))]
        public Percentage AvgLeftPedalSmoothness { get; init; }

        /// <summary>
        /// 左侧平均扭矩有效性
        /// </summary>
        [JsonPropertyName("avg_left_torque_effectiveness")]
        [JsonConverter(typeof(PercentageConverter))]
        public Percentage AvgLeftTorqueEffectiveness { get; init; }


        /// <summary>
        /// 右侧平衡占比
        /// </summary>
        [JsonPropertyName("right_balance")]
        [JsonConverter(typeof(PercentageConverter))]
        public Percentage RightBalance { get; init; }

        /// <summary>
        /// 右侧平均踩踏平滑度
        /// </summary>
        [JsonPropertyName("avg_right_pedal_smoothness")]
        [JsonConverter(typeof(PercentageConverter))]
        public Percentage AvgRightPedalSmoothness { get; init; }


        /// <summary>
        /// 右侧平均扭矩有效性
        /// </summary>
        [JsonPropertyName("avg_right_torque_effectiveness")]
        [JsonConverter(typeof(PercentageConverter))]
        public Percentage AvgRightTorqueEffectiveness { get; init; }


        [JsonPropertyName("left_right_balance")]
        internal double LeftRightBalance { get; init; }

        #endregion



        #region --不确定的字段--

        #region --设备信息(已经有EquipmentData不知道为何还有这个)--

        [JsonPropertyName("product")]
        internal int EquipmentProductId { get; init; }

        [JsonPropertyName("name")]
        internal string? EquipmentName { get; init; }

        [JsonPropertyName("name_cn")]
        internal string? EquipmentChineseName { get; init; }


        [JsonPropertyName("product_name")]
        internal string? EquipmentProductName { get; init; }

        [JsonPropertyName("manufacturer")]
        internal string? EquipmentManufacturer { get; init; }

        [JsonPropertyName("vendor")]
        internal string? EquipmentVendor { get; init; }

        #endregion

        #region --高度(已存在坡度中)--

        [JsonPropertyName("max_altitude")]
        internal double MaxAltitude { get; init; }

        [JsonPropertyName("avg_altitude")]
        internal double AvgAltitude { get; init; }

        [JsonPropertyName("min_altitude")]
        internal double MinAltitude { get; init; }

        #endregion


        [JsonPropertyName("workout_rating")]
        internal string? Rating { get; init; }

        [JsonPropertyName("segments_hr")]
        internal string? SegmentsHr { get; init; }

        [JsonPropertyName("segments_ca")]
        internal string? SegmentsCa { get; init; }

        [JsonPropertyName("is_like")]
        internal int IsLike { get; init; }

        [JsonPropertyName("detail")]
        internal string? Detail { get; init; }

        [JsonPropertyName("hidden")]
        internal int Hidden { get; init; }

        [JsonPropertyName("is_valid")]
        internal int IsValid { get; init; }

        [JsonPropertyName("segments_km")]
        internal IReadOnlyList<JsonElement>? SegmentsKm { get; init; }

        [JsonPropertyName("threed_workout")]
        internal string? ThreedWorkout { get; init; }

        [JsonPropertyName("loc_source")]
        internal int LocSource { get; init; }

        [JsonPropertyName("other_info")]
        internal JsonElement OtherInfo { get; init; }

        [JsonPropertyName("credits_raw")]
        internal double CreditsRaw { get; init; }

        [JsonPropertyName("merge_records")]
        internal IReadOnlyList<JsonElement>? MergeRecords { get; init; }

        [JsonPropertyName("desc")]
        internal string? Desc { get; init; }

        [JsonPropertyName("heart_source")]
        internal int HeartSource { get; init; }

        [JsonPropertyName("cadence_source")]
        internal int CadenceSource { get; init; }

        [JsonPropertyName("power_source")]
        internal int PowerSource { get; init; }

        [JsonPropertyName("segments_power")]
        internal int SegmentsPower { get; init; }

        [JsonPropertyName("is_ai_ready")]
        internal bool IsAiReady { get; init; }

        [JsonPropertyName("ai_short_analysis")]
        internal string? AiShortAnalysis { get; init; }

        [JsonPropertyName("validation")]
        internal JsonElement Validation { get; init; }

        [JsonPropertyName("is_tag_cvp")]
        internal bool IsTagCvp { get; init; }

        // 和Id相同
        [JsonPropertyName("workout_id")]
        internal long WorkoutId { get; init; }

        [JsonPropertyName("sport_detail")]
        internal int? SportDetail { get; init; }

        [JsonPropertyName("sport_editable")]
        internal bool SportEditable { get; init; }

        [JsonPropertyName("map_hidden")]
        internal bool MapHidden { get; init; }

        [JsonPropertyName("points_hidden")]
        internal bool PointsHidden { get; init; }

        #endregion


        /// <summary>
        /// 城市信息
        /// </summary>
        public sealed record class CitiesData
        {
            [JsonPropertyName("cities")]
            public ImmutableArray<int> CitieIds { get; init; } = [];
        }

        /// <summary>
        /// 坡度信息
        /// </summary>
        public sealed record class GradeData
        {
            /// <summary>
            /// 下坡距离
            /// </summary>
            [JsonPropertyName("down_distance")]
            [JsonConverter(typeof(MetersConverter))]
            public Length DownDistance { get; init; }

            /// <summary>
            /// 下坡时间
            /// </summary>
            [JsonPropertyName("down_duration")]
            [JsonConverter(typeof(SecondsConverter))]
            public TimeSpan DownDuration { get; init; }

            /// <summary>
            /// 平路距离
            /// </summary>
            [JsonPropertyName("flat_distance")]
            [JsonConverter(typeof(MetersConverter))]
            public Length FlatDistance { get; init; }
            /// <summary>
            /// 平路时间
            /// </summary>
            [JsonPropertyName("flat_duration")]
            [JsonConverter(typeof(SecondsConverter))]
            public TimeSpan FlatDuration { get; init; }

            /// <summary>
            /// 上坡距离
            /// </summary>
            [JsonPropertyName("up_distance")]
            [JsonConverter(typeof(MetersConverter))]
            public Length UpDistance { get; init; }

            /// <summary>
            /// 上坡时间
            /// </summary>
            [JsonPropertyName("up_duration")]
            [JsonConverter(typeof(SecondsConverter))]
            public TimeSpan UpDuration { get; init; }

            /// <summary>
            /// 垂直上升速度
            /// </summary>
            [JsonPropertyName("vam")]
            [JsonConverter(typeof(MetersPerHourConverter))]
            public Speed Vam { get; init; }


            /// <summary>
            /// 最高海拔
            /// </summary>
            [JsonPropertyName("max_altitude")]
            [JsonConverter(typeof(MetersConverter))]
            public Length MaxAltitude { get; init; }

            /// <summary>
            /// 平均海拔
            /// </summary>
            [JsonPropertyName("avg_altitude")]
            [JsonConverter(typeof(MetersConverter))]
            public Length AvgAltitude { get; init; }

            /// <summary>
            /// 最低海拔
            /// </summary>
            [JsonPropertyName("min_altitude")]
            [JsonConverter(typeof(MetersConverter))]
            public Length MinAltitude { get; init; }
        }

        /// <summary>
        /// 设备信息
        /// </summary>
        public sealed record class EquipmentData
        {
            /// <summary>
            /// 产品名称
            /// </summary>
            [JsonPropertyName("productName")]
            public string ProductName { get; init; } = string.Empty;


            [JsonPropertyName("product")]
            public JsonElement Product { get; init; }

            [JsonPropertyName("software_version")]
            public int SoftwareVersion { get; init; }

            [JsonPropertyName("timeCreated")]
            public string? TimeCreated { get; init; }

            [JsonPropertyName("serialNumber")]
            public int SerialNumber { get; init; }

            [JsonPropertyName("number")]
            public int Number { get; init; }


            [JsonPropertyName("hardware_version")]
            public int HardwareVersion { get; init; }

            [JsonPropertyName("manufacturer")]
            public string? Manufacturer { get; init; }

            [JsonPropertyName("name")]
            public string? Name { get; init; }

            [JsonPropertyName("name_cn")]
            public string? NameCn { get; init; }

            [JsonPropertyName("vendor")]
            public string? Vendor { get; init; }
        }

        /// <summary>
        /// 天气
        /// </summary>
        public sealed record class WeatherData
        {
            /// <summary> 最低温度 </summary>
            [JsonPropertyName("min_temp")]
            [JsonConverter(typeof(CelsiusConverter))]
            public Temperature MinTemperature { get; init; }

            /// <summary> 平均温度 </summary>
            [JsonPropertyName("avg_temp")]
            [JsonConverter(typeof(CelsiusConverter))]
            public Temperature AvgTemperature { get; init; }

            /// <summary> 最高温度 </summary>
            [JsonPropertyName("max_temp")]
            [JsonConverter(typeof(CelsiusConverter))]
            public Temperature MaxTemperature { get; init; }
        }
    }

    /// <summary>
    /// 用户
    /// </summary>
    public sealed record class UserData
    {
        /// <summary>  用户Id </summary>
        [JsonPropertyName("userid")]
        [JsonConverter(typeof(UserIdConverter))]
        public required UserId Id { get; init; }

        /// <summary>  用户名 </summary>
        [JsonPropertyName("username")]
        public required string Username { get; init; }

        /// <summary>  头像 </summary>
        [JsonPropertyName("avatar")]
        [JsonConverter(typeof(UrlToUriConverter))]
        public required Uri Avatar { get; init; }

        /// <summary> 勋章图标 </summary>
        [JsonPropertyName("medal_small")]
        public IReadOnlyList<MedalData> Medals { get; init; } = [];

        /// <summary> 等级 </summary>
        [JsonPropertyName("ulevel")]
        public required int Level { get; init; }

        /// <summary> 主俱乐部 </summary>
        [JsonPropertyName("main_team")]
        public string? MainTeam { get; init; }


        /// <summary> 是否是 Pro会员 </summary>
        [JsonPropertyName("is_pro")]
        public bool IsPro { get; init; }

        /// <summary> Pro会员 等级名称 </summary>
        [JsonPropertyName("pro_name")]
        public string? ProLevelName { get; init; }

        /// <summary> Pro会员 开通时间 </summary>
        [JsonPropertyName("pro_stime")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public required DateTimeOffset? ProStartTime { get; init; }

        /// <summary> Pro会员 到期时间 </summary>
        [JsonPropertyName("pro_etime")]
        [JsonConverter(typeof(UnixMillisecondsConverter))]
        public DateTimeOffset? ProEndTime { get; init; }


        /// <summary> 阈值功率 </summary>
        [JsonPropertyName("ftp")]
        [JsonConverter(typeof(WattsConverter))]
        public Power Ftp { get; init; }

        /// <summary> 阈值心率 </summary>
        [JsonPropertyName("lthr")]
        [JsonConverter(typeof(BeatsPerMinuteConverter))]
        public Frequency Lthr { get; init; }

        /// <summary> 最大心率 </summary>
        [JsonPropertyName("max_hr")]
        [JsonConverter(typeof(BeatsPerMinuteConverter))]
        public Frequency MaxHr { get; init; }

        /// <summary> 体重 </summary>
        [JsonPropertyName("weight")]
        [JsonConverter(typeof(KilogramsConverter))]
        public Mass Weight { get; init; }


        /// <summary> 踏频区间 </summary>
        [JsonPropertyName("segment_cadence")]
        [JsonConverter(typeof(BmpBandsConverter))]
        public ImmutableArray<Frequency> CadenceBands { get; init; } = [];

        /// <summary> 心率区间 </summary>
        [JsonPropertyName("segment_heart")]
        [JsonConverter(typeof(BmpBandsConverter))]
        public ImmutableArray<Frequency> HeartrateBands { get; init; } = [];

        /// <summary> 功率区间 </summary>
        [JsonPropertyName("segment_power")]
        [JsonConverter(typeof(WattsBandsConverter))]
        public ImmutableArray<Power> PowerBands { get; init; } = [];



        [JsonPropertyName("license_number")]
        internal string? LicenseNumber { get; init; }

        [JsonPropertyName("skin")]
        internal string? Skin { get; init; }

        [JsonPropertyName("skin_color")]
        internal string? SkinColor { get; init; }


        public readonly record struct MedalData
        {
            /// <summary> 勋章 Id </summary>
            [JsonPropertyName("mid")]
            [JsonConverter(typeof(MedalIdConverter))]
            public required MedalId Id { get; init; }

            /// <summary> 图标网址 </summary>
            [JsonPropertyName("url")]
            [JsonConverter(typeof(UrlToUriConverter))]
            public required Uri ImageUrl { get; init; }

            /// <summary> 等级 </summary>
            [JsonPropertyName("mlevel")]
            public required int Level { get; init; }
        }
    }

    /// <summary>
    /// 赛段
    /// </summary>
    public sealed record class SegmentData
    {
        /// <summary> 赛段 Id </summary>
        [JsonPropertyName("id")]
        [JsonConverter(typeof(SegmentIdConverter))]
        public required SegmentId Id { get; init; }

        /// <summary> 赛段标题 </summary>
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        /// <summary> 活动 Id </summary>
        [JsonPropertyName("workout_id")]
        [JsonConverter(typeof(ActivityIdConverter))]
        public required ActivityId ActivityId { get; init; }

        /// <summary> 路书 Id </summary>
        [JsonPropertyName("lushu_id")]
        [JsonConverter(typeof(RouteIdConverter))]
        public required RouteId RouteId { get; init; }

        /// <summary> 用时 </summary>
        [JsonPropertyName("duration")]
        public required TimeSpan Duration { get; init; }

        /// <summary> 排名 </summary>
        [JsonPropertyName("rank")]
        public required int Rank { get; init; }

        /// <summary> 是否是最佳成绩 </summary>
        [JsonPropertyName("is_pb")]
        public required bool IsPersonalBest { get; init; }



        [JsonPropertyName("start")]
        internal int Start { get; init; }

        [JsonPropertyName("end")]
        internal int End { get; init; }
    }
}