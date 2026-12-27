using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.UseCases;


public interface IImportActivityUseCase
{
    /// <summary>
    /// 从行者活动导入
    /// </summary>
    Task<ActivityId> FromXingZheAsync(
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default);
}
