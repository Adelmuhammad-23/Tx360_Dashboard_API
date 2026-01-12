using Volo.Abp.Modularity;

namespace Tx360_Dashboard_API;

[DependsOn(
    typeof(Tx360_Dashboard_APIApplicationModule),
    typeof(Tx360_Dashboard_APIDomainTestModule)
)]
public class Tx360_Dashboard_APIApplicationTestModule : AbpModule
{

}
