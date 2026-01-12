using Tx360_Dashboard_API.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Caching;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.Modularity;

namespace Tx360_Dashboard_API.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpCachingStackExchangeRedisModule),
    typeof(Tx360_Dashboard_APIEntityFrameworkCoreModule),
    typeof(Tx360_Dashboard_APIApplicationContractsModule)
    )]
public class Tx360_Dashboard_APIDbMigratorModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDistributedCacheOptions>(options => { options.KeyPrefix = "Tx360_Dashboard_API:"; });
    }
}
