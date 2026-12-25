using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Net;
using ThabeSoft.XingZheClient;


#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class XingZheClientDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加 行者客户端 相关的业务, 详情查看 <see cref="IXingZheClient"/>
        /// </summary>
        public IServiceCollection AddXingZheClient()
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
            descriptors.TryAddTransient<IXingZheClient>(sp => sp.GetRequiredService<XingZheClient>());

            return descriptors;
        }
    }
}