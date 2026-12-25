using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Import;

public interface IImporterProvider
{
    IImporter Get(SourceType sourceType);
}