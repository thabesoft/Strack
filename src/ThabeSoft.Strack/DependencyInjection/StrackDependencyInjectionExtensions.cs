using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Strack;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Hasher;
using ThabeSoft.Strack.Repositories.InMemory;
using ThabeSoft.Strack.Samples;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.Sources.Infos;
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
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IHasher, SHA256Hasher>());

            // 仓储
            descriptors.AddInMemoryRepository();

            // 内容
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IContentProvider, FitContentReader>());

            // 导出
            descriptors.TryAddSingleton<IExporterProvider, ExporterProvider>();
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IExporter, GpxV1_1Exporter>());

            // 用例
            descriptors.AddSingleton<ImportActivityUseCase>();
            descriptors.AddSingleton<ExportActivityUseCase>();

            return descriptors;
        }


        private void AddInMemoryRepository()
        {
            // 仓储
            descriptors.TryAddSingleton<IActivityRepository, InMemoryActivityRepository>();
            descriptors.TryAddSingleton<ISampleRepository, InMemorySampleRepository>();

            // 来源
            descriptors.TryAddSingleton<InMemorySourceRepository>();
            descriptors.TryAddSingleton<ISourceRepository>(sp => sp.GetRequiredService<InMemorySourceRepository>());
            descriptors.TryAddSingleton<IInMemorySourceRepositoryAccessor>(sp => sp.GetRequiredService<InMemorySourceRepository>());

            // 来源策略
            descriptors.TryAddEnumerable(ServiceDescriptor
                .Singleton<ISourceCreationStrategy, InMemorySourceRepository<XingZheSourceInfo>>());

            descriptors.TryAddEnumerable(ServiceDescriptor
                .Singleton<ISourceCreationStrategy, InMemorySourceRepository<IGPSportSourceInfo>>());

            descriptors.TryAddEnumerable(ServiceDescriptor
                .Singleton<ISourceCreationStrategy, InMemorySourceRepository<FitSourceInfo>>());
        }
    }
}