using ThabeSoft.Strack.XingZhe;

namespace ThabeSoft.Strack.Sources.Infos;


/// <summary>
/// 行者来源
/// </summary>
public sealed record class XingZheSourceInfo : SourceInfo
{
    public required XingZheUserId UserId
    {
        get; init => field = value
            .ThrowIfDefault("用户 Id 不可为默认值");
    }

    public required XingZheActivityId ActivityId
    {
        get; init => field = value
            .ThrowIfDefault("活动 Id 不可为默认值");
    }
}