using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Application
{
    [DependsOn()]
    public class ApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // All services with ITransientDependency will be auto-registered by Volo.Abp
            // No need to manually register them here
        }
    }
}
