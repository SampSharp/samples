using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rivershell.Data;
using SampSharp.OpenMp.Core;

namespace Rivershell;

public class Startup : IEcsStartup
{
    public void Initialize(IStartupContext context)
    {
        context.UseEntities();
    }

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<Teams>();
    }

    public void Configure(IEcsBuilder builder)
    {
    }
}
