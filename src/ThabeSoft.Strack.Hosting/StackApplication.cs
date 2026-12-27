using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ThabeSoft.Strack.Hosting;


public static class StackApplication
{
    public static IHostBuilder CreateBuilder()
    {
        return Host.CreateDefaultBuilder()
            .ConfigureServices(x => x
                .AddStrack()
                .AddStrackXingZhe()
                .AddStrackIGPSport()
                .AddStrackUseCases()
            );
    }

    public static IHost Create() => CreateBuilder().Build();
}
