namespace ThabeSoft.Strack.XingZhe;


public interface IXingZheImporter
{
    Task ImportAsync(
        long activityId,
        CancellationToken cancellationToken = default);
}
