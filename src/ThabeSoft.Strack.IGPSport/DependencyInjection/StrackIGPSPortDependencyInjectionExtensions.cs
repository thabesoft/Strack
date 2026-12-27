using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.IGPSport;


#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class StrackIGPSPortDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public IServiceCollection AddStrackIGPSport()
        {
            descriptors.AddOptions<IGPSPortOptions>()
                .BindConfiguration(IGPSPortOptions.SelectionPath)
                .ValidateOnStart();

            descriptors
                .AddHttpClient<IGPSportClient>((sp, client) =>
                {
                    var optinos = sp.GetRequiredService<IOptions<IGPSPortOptions>>().Value;
                    client.BaseAddress = optinos.BaseAddress;
                    client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(optinos.Authorization);
                    
                });

            descriptors.TryAddTransient<IGPSportClient>();
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IContentQueryHandler, IGPSportContentProvider>());

            return descriptors;
        }
    }
}