using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Strack;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Export;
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
            // 导出
            descriptors.TryAddSingleton<IExporterProvider, ExporterProvider>();
            descriptors.TryAddSingleton<IExporter, GpxV1_1Exporter>();
            descriptors.TryAddSingleton<IExporter, TcxV2_0Exporter>();

            // 仓储
            descriptors.TryAddSingleton<IActivityRepository, ActivityRepository>();
            descriptors.TryAddSingleton<ISampleRepository, SampleRepository>();

            // 行者
            descriptors.TryAddSingleton<IXingZheImporter, XingZheImporter>();
            descriptors.TryAddSingleton<IXingZheSourceRepository, XingZheSourceRepository>();

            return descriptors;
        }
    }
}