using ThabeSoft.Strack.UseCases;

#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class StrackUseCasesDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public IServiceCollection AddStrackUseCases()
        {
            // 用例
            descriptors.AddSingleton<IImportActivityUseCase, ImportActivityUseCase>();
            descriptors.AddSingleton<IExportActivityUseCase, ExportActivityUseCase>();

            return descriptors;
        }
    }
}