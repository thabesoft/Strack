using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ThabeSoft.Strack.Hosting;

namespace ThabeSoft.Strack.IntegrationTests.Internals;


internal class TestService
{
    private static readonly IHost _host;

    static TestService()
    {
        _host = StackApplication.CreateBuilder()
            .ConfigureAppConfiguration((_, config) => config
               .AddUserSecrets<TestService>(optional: false, reloadOnChange: false)
            )
            .ConfigureServices(x => x
                .AddOptions<TestOptions>().BindConfiguration(TestOptions.SelectionPath)
            )
            .Build();

        _host.Start();
    }

    public static TService Get<TService>() where TService : class =>
       _host.Services.GetRequiredService<TService>();
}