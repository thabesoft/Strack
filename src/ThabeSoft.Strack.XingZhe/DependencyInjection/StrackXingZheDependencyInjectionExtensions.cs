using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Net;
using ThabeSoft.Strack.Contents;
using ThabeSoft.Strack.XingZhe;


#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class StrackXingZheDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public IServiceCollection AddStrackXingZhe()
        {
            descriptors.AddOptions<XingZheOptions>()
                .BindConfiguration(XingZheOptions.SelectionPath)
                .ValidateOnStart();

            descriptors
                .AddHttpClient<XingZheClient>((sp, client) =>
                {
                    var optinos = sp.GetRequiredService<IOptions<XingZheOptions>>().Value;
                    client.BaseAddress = optinos.BaseAddress;
                })
                .ConfigurePrimaryHttpMessageHandler(sp =>
                {
                    var optinos = sp.GetRequiredService<IOptions<XingZheOptions>>().Value;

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

            descriptors.TryAddTransient<XingZheClient>();
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IContentProvider, XingZheContentProvider>());

            return descriptors;
        }
    }
}