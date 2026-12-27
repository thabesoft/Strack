using ThabeSoft.Strack.IGPSport;

namespace ThabeSoft.Strack.Sources.Infos;


/// <summary>
/// 迹驰来源
/// </summary>
public sealed record class IGPSportSourceInfo : SourceInfo
{
    public required IGPSportUserId UserId
    {
        get; init => field = value
            .ThrowIfDefault("用户 Id 不可为默认值");
    }

    public required IGPSportActivityId ActivityId
    {
        get; init => field = value
            .ThrowIfDefault("活动 Id 不可为默认值");
    }
}