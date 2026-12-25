using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ThabeSoft.Strack.IntegrationTests.Internals;


internal static class TestService
{
    public static TService Get<TService>() where TService : class =>
       TestHost.Default.Services.GetRequiredService<TService>();
}


internal sealed class TestHost : IDisposable
{
    public static TestHost Default { get; } = CreateAsync(true, CancellationToken.None)
        .GetAwaiter()
        .GetResult();
    public static Task<TestHost> CreateAsync(CancellationToken cancellationToken = default) => CreateAsync(false, cancellationToken);


    private readonly IHost _host;
    private readonly bool _isDefault;

    private TestHost(IHost host, bool isDefault) =>
        (_host, _isDefault) = (host, isDefault);

    public IServiceProvider Services => _host.Services;


    private static async Task<TestHost> CreateAsync(
            bool isDefault,
            CancellationToken cancellationToken)
    {
        var host = Host.CreateDefaultBuilder()
           .UseEnvironment("Tests")
           .ConfigureAppConfiguration((_, config) => config
               .AddUserSecrets<XingZheClientTests>(optional: false, reloadOnChange: false)
           )
           .ConfigureServices(services => services
                .AddStrack()
                .AddXingZheClient()
                .AddOptions<TestOptions>().BindConfiguration(TestOptions.SelectionPath)
           )
           .Build();

        try
        {
            await host.StartAsync(cancellationToken);
            return new(host, isDefault);
        }
        catch
        {
            host.Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        if (!_isDefault) _host.Dispose();
    }
}