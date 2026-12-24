using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Json.Converters;
using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动响应
/// </summary>
public sealed record class ActivityData
{
    /// <summary> 训练 </summary>
    [JsonPropertyName("workout")]
    public required WorkoutData Workout { get; init; }

    /// <summary> 用户 </summary>
    [JsonPropertyName("user")]
    public required UserData User { get; init; }

    /// <summary> 路段(赛段) </summary>
    [JsonPropertyName("segments")]
    public IReadOnlyList<SegmentDto>? Segments { get; init; }


    /// <summary> 坡度 </summary>
    [JsonPropertyName("slopes")]
    internal IReadOnlyList<JsonElement>? Slopes { get; init; }

    /// <summary> 圈 </summary>
    [JsonPropertyName("laps")]
    internal IReadOnlyList<JsonElement>? Laps { get; init; }

    [JsonPropertyName("pois")]
    internal IReadOnlyList<JsonElement>? Pois { get; init; }


    public sealed record class WorkoutData
    {
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        [JsonPropertyName("id")]
        public required long Id { get; init; }

        [JsonPropertyName("sport")]
        public required ActivityType ActivityType { get; init; }

        [JsonPropertyName("sport_detail")]
        public int? SportDetail { get; init; }

        [JsonPropertyName("sport_editable")]
        public bool SportEditable { get; init; }

        [JsonPropertyName("map_hidden")]
        public bool MapHidden { get; init; }

        [JsonPropertyName("points_hidden")]
        public bool PointsHidden { get; init; }

        [JsonPropertyName("like_count")]
        public int LikeCount { get; init; }

        [JsonPropertyName("comment_count")]
        public int CommentCount { get; init; }

        [JsonPropertyName("workout_id")]
        public long WorkoutId { get; init; }

        [JsonPropertyName("avg_speed")]
        public double AvgSpeed { get; init; }

        [JsonPropertyName("max_speed")]
        public double MaxSpeed { get; init; }

        [JsonPropertyName("hidden")]
        public int Hidden { get; init; }

        [JsonPropertyName("duration")]
        public int DurationSeconds { get; init; }

        [JsonPropertyName("is_valid")]
        public int IsValid { get; init; }

        [JsonPropertyName("is_merge")]
        public bool IsMerge { get; init; }

        [JsonPropertyName("calories")]
        public long CaloriesRaw { get; init; }


        [JsonPropertyName("start_time")]
        [JsonConverter(typeof(UnixMillisecondsToDateTimeOffsetJsonConverter))]
        public DateTimeOffset StartTime { get; init; }

        [JsonPropertyName("end_time")]
        [JsonConverter(typeof(UnixMillisecondsToDateTimeOffsetJsonConverter))]
        public DateTimeOffset EndTime { get; init; }


        [JsonPropertyName("upload_time")]
        public string? UploadTime { get; init; }

        [JsonPropertyName("distance")]
        public double DistanceMeters { get; init; }

        [JsonPropertyName("uuid")]
        public required string Uuid { get; init; }

        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; init; }

        [JsonPropertyName("point_counts")]
        public int PointCounts { get; init; }

        [JsonPropertyName("elevation_gain")]
        public double ElevationGainMeters { get; init; }

        [JsonPropertyName("elevation_loss")]
        public double ElevationLossMeters { get; init; }

        [JsonPropertyName("detail")]
        public string? Detail { get; init; }

        [JsonPropertyName("credits")]
        public double Credits { get; init; }

        [JsonPropertyName("credits_raw")]
        public double CreditsRaw { get; init; }

        [JsonPropertyName("cities")]
        public CitiesData? Cities { get; init; }

        [JsonPropertyName("segments_km")]
        public IReadOnlyList<JsonElement>? SegmentsKm { get; init; }

        [JsonPropertyName("threed_workout")]
        public string? ThreedWorkout { get; init; }

        [JsonPropertyName("user")]
        public long User { get; init; }

        [JsonPropertyName("loc_source")]
        public int LocSource { get; init; }

        [JsonPropertyName("other_info")]
        public JsonElement OtherInfo { get; init; }

        [JsonPropertyName("grade_data")]
        public GradeDataData? GradeData { get; init; }

        [JsonPropertyName("equipment_info")]
        public IReadOnlyList<EquipmentInfoData>? EquipmentInfo { get; init; }

        [JsonPropertyName("desc")]
        public string? Desc { get; init; }

        [JsonPropertyName("source")]
        public string? Source { get; init; }

        [JsonPropertyName("weather")]
        public WeatherData? Weather { get; init; }

        [JsonPropertyName("is_fit")]
        public bool IsFit { get; init; }

        [JsonPropertyName("merge_records")]
        public IReadOnlyList<JsonElement>? MergeRecords { get; init; }

        [JsonPropertyName("product")]
        public int Product { get; init; }

        [JsonPropertyName("product_name")]
        public string? ProductName { get; init; }

        [JsonPropertyName("manufacturer")]
        public string? Manufacturer { get; init; }

        [JsonPropertyName("segments_hr")]
        public string? SegmentsHr { get; init; }

        [JsonPropertyName("segments_ca")]
        public string? SegmentsCa { get; init; }

        [JsonPropertyName("min_grade")]
        public double MinGrade { get; init; }

        [JsonPropertyName("max_grade")]
        public double MaxGrade { get; init; }

        [JsonPropertyName("avg_grade")]
        public double AvgGrade { get; init; }

        [JsonPropertyName("max_cadence")]
        public double MaxCadence { get; init; }

        [JsonPropertyName("avg_cadence")]
        public double AvgCadence { get; init; }

        [JsonPropertyName("max_heartrate")]
        public double MaxHeartrate { get; init; }

        [JsonPropertyName("avg_heartrate")]
        public double AvgHeartrate { get; init; }

        [JsonPropertyName("hr_max")]
        public double HrMax { get; init; }

        [JsonPropertyName("hr_threshold")]
        public double HrThreshold { get; init; }

        [JsonPropertyName("power_max")]
        public double PowerMax { get; init; }

        [JsonPropertyName("power_avg")]
        public double PowerAvg { get; init; }

        [JsonPropertyName("power_np")]
        public double PowerNp { get; init; }

        [JsonPropertyName("power_if")]
        public double PowerIf { get; init; }

        [JsonPropertyName("power_vi")]
        public double PowerVi { get; init; }

        [JsonPropertyName("power_tss")]
        public double PowerTss { get; init; }

        [JsonPropertyName("power_ftp")]
        public double PowerFtp { get; init; }

        [JsonPropertyName("left_balance")]
        public double LeftBalance { get; init; }

        [JsonPropertyName("right_balance")]
        public double RightBalance { get; init; }

        [JsonPropertyName("left_right_balance")]
        public double LeftRightBalance { get; init; }

        [JsonPropertyName("avg_left_pedal_smoothness")]
        public double AvgLeftPedalSmoothness { get; init; }

        [JsonPropertyName("avg_right_pedal_smoothness")]
        public double AvgRightPedalSmoothness { get; init; }

        [JsonPropertyName("avg_left_torque_effectiveness")]
        public double AvgLeftTorqueEffectiveness { get; init; }

        [JsonPropertyName("avg_right_torque_effectiveness")]
        public double AvgRightTorqueEffectiveness { get; init; }

        [JsonPropertyName("heart_source")]
        public int HeartSource { get; init; }

        [JsonPropertyName("cadence_source")]
        public int CadenceSource { get; init; }

        [JsonPropertyName("power_source")]
        public int PowerSource { get; init; }

        [JsonPropertyName("segments_power")]
        public int SegmentsPower { get; init; }

        [JsonPropertyName("max_altitude")]
        public double MaxAltitude { get; init; }

        [JsonPropertyName("avg_altitude")]
        public double AvgAltitude { get; init; }

        [JsonPropertyName("min_altitude")]
        public double MinAltitude { get; init; }

        [JsonPropertyName("is_like")]
        public int IsLike { get; init; }

        [JsonPropertyName("is_ai_ready")]
        public bool IsAiReady { get; init; }

        [JsonPropertyName("ai_short_analysis")]
        public string? AiShortAnalysis { get; init; }

        [JsonPropertyName("validation")]
        public JsonElement Validation { get; init; }

        [JsonPropertyName("is_tag_cvp")]
        public bool IsTagCvp { get; init; }

        [JsonPropertyName("workout_rating")]
        public string? WorkoutRating { get; init; }

        [JsonPropertyName("name")]
        public string? Name { get; init; }

        [JsonPropertyName("name_cn")]
        public string? NameCn { get; init; }

        [JsonPropertyName("vendor")]
        public string? Vendor { get; init; }


        public readonly record struct CitiesData
        {
            [JsonPropertyName("cities")]
            public IReadOnlyList<int>? Cities { get; init; }
        }
        public readonly record struct GradeDataData
        {
            [JsonPropertyName("down_distance")]
            public double DownDistance { get; init; }

            [JsonPropertyName("down_duration")]
            public int DownDuration { get; init; }

            [JsonPropertyName("flat_distance")]
            public double FlatDistance { get; init; }

            [JsonPropertyName("flat_duration")]
            public int FlatDuration { get; init; }

            [JsonPropertyName("up_distance")]
            public double UpDistance { get; init; }

            [JsonPropertyName("up_duration")]
            public int UpDuration { get; init; }

            [JsonPropertyName("vam")]
            public double Vam { get; init; }

            [JsonPropertyName("max_altitude")]
            public double MaxAltitude { get; init; }

            [JsonPropertyName("avg_altitude")]
            public double AvgAltitude { get; init; }

            [JsonPropertyName("min_altitude")]
            public double MinAltitude { get; init; }
        }
        public readonly record struct EquipmentInfoData
        {
            [JsonPropertyName("product")]
            public int Product { get; init; }

            [JsonPropertyName("software_version")]
            public int SoftwareVersion { get; init; }

            [JsonPropertyName("timeCreated")]
            public string? TimeCreated { get; init; }

            [JsonPropertyName("serialNumber")]
            public int SerialNumber { get; init; }

            [JsonPropertyName("number")]
            public int Number { get; init; }

            [JsonPropertyName("productName")]
            public string? ProductName { get; init; }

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
        public readonly record struct WeatherData
        {
            [JsonPropertyName("min_temp")]
            public double MinTemp { get; init; }

            [JsonPropertyName("avg_temp")]
            public double AvgTemp { get; init; }

            [JsonPropertyName("max_temp")]
            public double MaxTemp { get; init; }
        }
    }
    public sealed record class UserData
    {
        /// <summary>  用户Id </summary>
        [JsonPropertyName("userid")]
        public required long UserId { get; init; }

        /// <summary>  用户名 </summary>
        [JsonPropertyName("username")]
        public required string Username { get; init; }

        /// <summary>  头像 </summary>
        [JsonPropertyName("avatar")]
        [JsonConverter(typeof(UriUrlJsonConverter))]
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
        [JsonConverter(typeof(UnixMillisecondsToDateTimeOffsetJsonConverter))]
        public required DateTimeOffset? ProStartTime { get; init; }

        /// <summary> Pro会员 到期时间 </summary>
        [JsonPropertyName("pro_etime")]
        [JsonConverter(typeof(UnixMillisecondsToDateTimeOffsetJsonConverter))]
        public DateTimeOffset? ProEndTime { get; init; }


        /// <summary> 阈值功率 </summary>
        [JsonPropertyName("ftp")]
        [JsonConverter(typeof(WattsToPowerJsonConverter))]
        public Power Ftp { get; init; }

        /// <summary> 阈值心率 </summary>
        [JsonPropertyName("lthr")]
        [JsonConverter(typeof(BeatsPerMinuteToFrequencyJsonConverter))]
        public Frequency Lthr { get; init; }

        /// <summary> 最大心率 </summary>
        [JsonPropertyName("max_hr")]
        [JsonConverter(typeof(BeatsPerMinuteToFrequencyJsonConverter))]
        public Frequency MaxHr { get; init; }

        /// <summary> 体重 </summary>
        [JsonPropertyName("weight")]
        [JsonConverter(typeof(KilogramsToMassJsonConverter))]
        public Mass Weight { get; init; }


        /// <summary> 踏频区间 </summary>
        [JsonPropertyName("segment_cadence")]
        [JsonConverter(typeof(XingZheBmpBandsToImmutableArrayJsonConverter))]
        public ImmutableArray<Frequency> CadenceBands { get; init; } = [];

        /// <summary> 心率区间 </summary>
        [JsonPropertyName("segment_heart")]
        [JsonConverter(typeof(XingZheBmpBandsToImmutableArrayJsonConverter))]
        public ImmutableArray<Frequency> HeartrateBands { get; init; } = [];

        /// <summary> 功率区间 </summary>
        [JsonPropertyName("segment_power")]
        [JsonConverter(typeof(XingZheWattsBandsToImmutableArrayJsonConverter))]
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
            public required int Id { get; init; }

            /// <summary> 图标网址 </summary>
            [JsonPropertyName("url")]
            [JsonConverter(typeof(UriUrlJsonConverter))]
            public required Uri ImageUrl { get; init; }

            /// <summary> 等级 </summary>
            [JsonPropertyName("mlevel")]
            public required int Level { get; init; }
        }
    }
    public readonly record struct SegmentDto
    {
        [JsonPropertyName("id")]
        public long Id { get; init; }

        [JsonPropertyName("title")]
        public string? Title { get; init; }

        [JsonPropertyName("workout_id")]
        public long WorkoutId { get; init; }

        [JsonPropertyName("lushu_id")]
        public long LushuId { get; init; }

        [JsonPropertyName("duration")]
        public string? Duration { get; init; }

        [JsonPropertyName("start")]
        public int Start { get; init; }

        [JsonPropertyName("end")]
        public int End { get; init; }

        [JsonPropertyName("rank")]
        public int Rank { get; init; }

        [JsonPropertyName("is_pb")]
        public bool IsPb { get; init; }
    }
}