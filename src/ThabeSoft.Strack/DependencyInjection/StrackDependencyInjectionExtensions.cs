using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.Repositories.InMemory;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.XingZhe;


#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class StrackDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public IServiceCollection AddStrack()
        {
            // 导入
            descriptors.TryAddSingleton<IImporterProvider, ImporterProvider>();
            descriptors.TryAddSingleton<IImporter, XingZheImporter>();

            // 导出
            descriptors.TryAddSingleton<IExporterProvider, ExporterProvider>();
            descriptors.TryAddSingleton<IExporter, GpxV1_1Exporter>();
            descriptors.TryAddSingleton<IExporter, TcxV2_0Exporter>();

            // 仓储
            descriptors.AddInMemoryRepositories();

            return descriptors;
        }


        private void AddInMemoryRepositories()
        {
            descriptors.TryAddSingleton<IActivityRepository, InMemoryActivityRepository>();
            descriptors.TryAddSingleton<ISampleRepository, InMemorySampleRepository>();
            descriptors.TryAddSingleton<IXingZheSourceRepository, InMemoryXingZheSourceRepository>();
        }
    }
}