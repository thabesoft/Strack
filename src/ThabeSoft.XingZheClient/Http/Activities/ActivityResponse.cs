using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Primitives;
using static ThabeSoft.XingZheClient.Activities.ActivityDetail;

namespace ThabeSoft.XingZheClient.Http.Activities;


/// <summary>
/// 活动响应
/// </summary>
public sealed record class ActivityResponse
{
    public ActivityDetail ToActivityDetail()
    {
        var w = Workout;
        var u = User;

        return new ActivityDetail
        {
            Id = w.Id,
            Uuid = Guid.Parse(w.Uuid),
            Title = w.Title,
            SportType = (ActivityType)w.Sport,
            StartTime = w.StartTimeMs.ToUnixTime().ToDateTimeOffset(TimeSpan.FromHours(8)),
            EndTime = w.EndTimeMs.ToUnixTime().ToDateTimeOffset(TimeSpan.FromHours(8)),
            Duration = w.DurationSeconds.ToSeconds(),
            Distance = w.DistanceMeters.ToMeters(),
            AvgSpeed = w.AvgSpeed.ToMetersPerSecond(),
            MaxSpeed = w.MaxSpeed.ToMetersPerSecond(),
            ElevationGain = w.ElevationGainMeters.ToMeters(),
            ElevationLoss = w.ElevationLossMeters.ToMeters(),
            PointCount = w.PointCounts,
            AvgAltitude = w.AvgAltitude.ToMeters(),
            MaxAltitude = w.MaxAltitude.ToMeters(),
            MinAltitude = w.MinAltitude.ToMeters(),
            AvgHeartrate = w.AvgHeartrate.ToPerMinute().PositiveOrNull(),
            MaxHeartrate = w.MaxHeartrate.ToPerMinute().PositiveOrNull(),
            AvgCadence = w.AvgCadence.ToPerMinute().PositiveOrNull(),
            MaxCadence = w.MaxCadence.ToPerMinute().PositiveOrNull(),
            AvgPower = w.PowerAvg.ToWatts().PositiveOrNull(),
            MaxPower = w.PowerMax.ToWatts().PositiveOrNull(),
            Rating = w.WorkoutRating,
            Description = w.Desc,
            Thumbnail = w.Thumbnail,
            UploadTime = DateTimeOffset.TryParseExact(w.UploadTime, "yyyy-MM-dd HH:mm:ss", null, DateTimeStyles.None, out var upload) ? upload : null,
            Calories = w.CaloriesRaw.ToCalories(),
            CityIds = w.Cities?.Cities?.ToImmutableArray() ?? [],

            Author = new ActivityAuthor
            {
                UserId = u.UserId,
                Username = u.Username ?? "",
                Avatar = u.Avatar,
                Level = u.ULevel,
                MainTeam = u.MainTeam,
                IsPro = u.IsPro,
                ProName = u.ProName,
                Ftp = u.Ftp.ToWatts().PositiveOrNull(),
                Lthr = u.Lthr.ToPerMinute().PositiveOrNull(),
                MaxHeartRate = u.MaxHr.ToPerMinute().PositiveOrNull(),
                Weight = u.Weight?.ToKilograms()
            },

            Slopes = [],
            Segments = Segments?.Select(s => new ActivitySegment
            {
                Id = s.Id,
                Title = s.Title ?? "",
                WorkoutId = s.WorkoutId,
                LushuId = s.LushuId,
                Duration = TimeSpan.TryParseExact(s.Duration, "HH:mm:ss", null, out var duration) ? duration : TimeSpan.Zero,
                Start = s.Start,
                End = s.End,
                Rank = s.Rank,
                IsPersonalBest = s.IsPb
            }).ToImmutableArray() ?? [],

            Laps = [],
            Pois = [],

            Device = new ActivityDevice
            {
                ProductName = w.ProductName,
                Manufacturer = w.Manufacturer,
                Name = w.Name,
                NameCn = w.NameCn,
                Vendor = w.Vendor,
                Source = w.Source
            },

            Weather = w.Weather is not WeatherDto weatherDto
                ? null
                : new ActivityWeather
                {
                    MinTemperature = weatherDto.MinTemp.ToCelsius(),
                    AvgTemperature = weatherDto.AvgTemp.ToCelsius(),
                    MaxTemperature = weatherDto.MaxTemp.ToCelsius()
                },

            GradeSummary = w.GradeData is not GradeDataDto gradeDatDto
                ? null
                : new ActivityGradeSummary
                {
                    DownDistance = gradeDatDto.DownDistance.ToMeters(),
                    DownDuration = gradeDatDto.DownDuration.ToSeconds(),
                    FlatDistance = gradeDatDto.FlatDistance.ToMeters(),
                    FlatDuration = gradeDatDto.FlatDuration.ToSeconds(),
                    UpDistance = gradeDatDto.UpDistance.ToMeters(),
                    UpDuration = gradeDatDto.UpDuration.ToSeconds(),
                    Vam = gradeDatDto.Vam.ToMetersPerHour()
                }
        };
    }



    [JsonPropertyName("workout")]
    public required WorkoutDto Workout { get; init; }

    [JsonPropertyName("user")]
    public required UserDto User { get; init; }

    [JsonPropertyName("slopes")]
    public IReadOnlyList<JsonElement>? Slopes { get; init; }

    [JsonPropertyName("segments")]
    public IReadOnlyList<SegmentDto>? Segments { get; init; }

    [JsonPropertyName("pois")]
    public IReadOnlyList<JsonElement>? Pois { get; init; }

    [JsonPropertyName("laps")]
    public IReadOnlyList<JsonElement>? Laps { get; init; }


    public readonly record struct WorkoutDto
    {
        [JsonPropertyName("title")]
        public required string Title { get; init; }

        [JsonPropertyName("id")]
        public required long Id { get; init; }

        [JsonPropertyName("sport")]
        public required int Sport { get; init; }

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
        public long StartTimeMs { get; init; }

        [JsonPropertyName("end_time")]
        public long EndTimeMs { get; init; }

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
        public WorkoutCitiesDto? Cities { get; init; }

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
        public GradeDataDto? GradeData { get; init; }

        [JsonPropertyName("equipment_info")]
        public IReadOnlyList<EquipmentInfoDto>? EquipmentInfo { get; init; }

        [JsonPropertyName("desc")]
        public string? Desc { get; init; }

        [JsonPropertyName("source")]
        public string? Source { get; init; }

        [JsonPropertyName("weather")]
        public WeatherDto? Weather { get; init; }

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
    }
    public readonly record struct WorkoutCitiesDto
    {
        [JsonPropertyName("cities")]
        public IReadOnlyList<int>? Cities { get; init; }
    }
    public readonly record struct GradeDataDto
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
    public readonly record struct EquipmentInfoDto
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
    public readonly record struct WeatherDto
    {
        [JsonPropertyName("min_temp")]
        public double MinTemp { get; init; }

        [JsonPropertyName("avg_temp")]
        public double AvgTemp { get; init; }

        [JsonPropertyName("max_temp")]
        public double MaxTemp { get; init; }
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
    public readonly record struct UserDto
    {
        [JsonPropertyName("userid")]
        public long UserId { get; init; }

        [JsonPropertyName("username")]
        public string? Username { get; init; }

        [JsonPropertyName("avatar")]
        public string? Avatar { get; init; }

        [JsonPropertyName("medal_small")]
        public IReadOnlyList<MedalDto>? MedalSmall { get; init; }

        [JsonPropertyName("ulevel")]
        public int ULevel { get; init; }

        [JsonPropertyName("main_team")]
        public string? MainTeam { get; init; }

        [JsonPropertyName("license_number")]
        public string? LicenseNumber { get; init; }

        [JsonPropertyName("skin")]
        public string? Skin { get; init; }

        [JsonPropertyName("skin_color")]
        public string? SkinColor { get; init; }

        [JsonPropertyName("pro_name")]
        public string? ProName { get; init; }

        [JsonPropertyName("pro_stime")]
        public long? ProStime { get; init; }

        [JsonPropertyName("pro_etime")]
        public long? ProEtime { get; init; }

        [JsonPropertyName("is_pro")]
        public bool IsPro { get; init; }

        [JsonPropertyName("ftp")]
        public double Ftp { get; init; }

        [JsonPropertyName("lthr")]
        public double Lthr { get; init; }

        [JsonPropertyName("max_hr")]
        public double MaxHr { get; init; }

        [JsonPropertyName("weight")]
        public double? Weight { get; init; }

        [JsonPropertyName("segment_cadence")]
        public string? SegmentCadence { get; init; }

        [JsonPropertyName("segment_heart")]
        public string? SegmentHeart { get; init; }

        [JsonPropertyName("segment_power")]
        public string? SegmentPower { get; init; }
    }
    public readonly record struct MedalDto
    {
        [JsonPropertyName("url")]
        public string? Url { get; init; }

        [JsonPropertyName("mlevel")]
        public int MLevel { get; init; }

        [JsonPropertyName("mid")]
        public int Mid { get; init; }
    }
}