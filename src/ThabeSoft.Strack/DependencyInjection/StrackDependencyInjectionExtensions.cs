using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Strack;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.Repositories;
using ThabeSoft.Strack.Repositories.InMemory;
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
            // 导入
            descriptors.TryAddSingleton<IImporterProvider, ImporterProvider>();

            // 导出
            descriptors.TryAddSingleton<IExporterProvider, ExporterProvider>();
            descriptors.TryAddSingleton<IExporter, GpxV1_1Exporter>();

            // 仓储
            descriptors.AddInMemoryRepositories();

            // 用例
            descriptors.AddUseCases();

            return descriptors;
        }

        private void AddUseCases()
        {
            descriptors.AddSingleton<ImportActivityUseCase>();
            descriptors.AddSingleton<ExportActivityUseCase>();


            descriptors.AddSingleton<StrackUseCases.ExportActivityToFile>(sp => sp
                .GetRequiredService<ExportActivityUseCase>().ToFileAsync);
            descriptors.AddSingleton<StrackUseCases.ExportActivityToText>(sp => sp
                .GetRequiredService<ExportActivityUseCase>().ToTextAsync);

            descriptors.AddSingleton<StrackUseCases.ImportActivityFromXingZhe>(sp => sp
                .GetRequiredService<ImportActivityUseCase>().FromXingActivityZheAsync);

        }

        private void AddInMemoryRepositories()
        {
            descriptors.TryAddSingleton<IActivityRepository, InMemoryActivityRepository>();
            descriptors.TryAddSingleton<ISampleRepository, InMemorySampleRepository>();
            descriptors.TryAddSingleton<IXingZheSourceRepository, InMemoryXingZheSourceRepository>();
        }
    }
}