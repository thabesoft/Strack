using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Net;
using ThabeSoft.XingZheClient;
using ThabeSoft.XingZheClient.Export;
using ThabeSoft.XingZheClient.Http;


#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


public static class XingZheClientServiceCollectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加 行者客户端 相关的业务, 详情查看 <see cref="IXingZheClient"/>
        /// </summary>
        public IServiceCollection AddXingZheClient()
        {
            descriptors.AddOptions<XingZheClientOptions>()
                .BindConfiguration(XingZheClientOptions.SelectionPath)
                .ValidateOnStart();

            descriptors.AddXingZheHttpClient();
            descriptors.AddXingZheExport();

            descriptors.TryAddScoped<IXingZheClient, XingZheClient>();

            return descriptors;
        }

        private void AddXingZheHttpClient()
        {
            descriptors.AddHttpClient<XingZheHttpClient>((sp, client) =>
            {
                var optinos = sp.GetRequiredService<IOptions<XingZheClientOptions>>().Value;
                client.BaseAddress = optinos.BaseAddress;
            })
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var optinos = sp.GetRequiredService<IOptions<XingZheClientOptions>>().Value;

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

            descriptors.TryAddTransient<XingZheHttpClient>();
            descriptors.TryAddTransient<IXingZheHttpClient>(sp => sp.GetRequiredService<XingZheHttpClient>());
        }
        private void AddXingZheExport()
        {
            descriptors.TryAddSingleton<IActivityExporterProvider, ActivityExporterProvider>();
            descriptors.TryAddSingleton<IActivityExporter, GpxV1_1ActivityExporter>();
        }
    }
}