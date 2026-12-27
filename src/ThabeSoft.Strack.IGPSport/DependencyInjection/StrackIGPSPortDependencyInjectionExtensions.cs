using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Net;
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
                })
                .ConfigurePrimaryHttpMessageHandler(sp =>
                {
                    var optinos = sp.GetRequiredService<IOptions<IGPSPortOptions>>().Value;

                    var cookies = new CookieContainer();
                    foreach (var i in optinos.Cookies)
                    {
                        var cookie = new Cookie(i.Name, i.Value, i.Path, i.Domain);
                        cookies.Add(cookie);
                    }

                    return new HttpClientHandler
                    {
                        CookieContainer = cookies,
                        UseCookies = true
                    };
                });

            descriptors.TryAddTransient<IGPSportClient>();
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IContentProvider, IGPSportContentProvider>());

            return descriptors;
        }
    }
}