using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Strack;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Hasher;
using ThabeSoft.Strack.Repositories.InMemory;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.UseCases;



#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class StrackDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public IServiceCollection AddStrack()
        {
            // 哈希
            descriptors.TryAddSingleton<HashProvider>();
            descriptors.TryAddSingleton<IHasher, SHA256Hasher>();

            // 仓储
            descriptors.TryAddSingleton<IActivityRepository, InMemoryActivityRepository>();
            descriptors.TryAddSingleton<ISampleRepository, InMemorySampleRepository>();
            descriptors.TryAddSingleton<ISourceRepository, InMemorySourceRepository>();


            // 导入
            descriptors.TryAddSingleton<IContentProvider, FitContentReader>();

            // 导出
            descriptors.TryAddSingleton<IExporterProvider, ExporterProvider>();
            descriptors.TryAddSingleton<IExporter, GpxV1_1Exporter>();

            // 用例
            descriptors.AddSingleton<ImportActivityUseCase>();
            descriptors.AddSingleton<ExportActivityUseCase>();

            return descriptors;
        }
    }
}