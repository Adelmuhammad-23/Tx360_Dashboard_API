using Volo.Abp.Modularity;

namespace Tx360_Dashboard_API;

[DependsOn(
    typeof(Tx360_Dashboard_APIDomainModule),
    typeof(Tx360_Dashboard_APITestBaseModule)
)]
public class Tx360_Dashboard_APIDomainTestModule : AbpModule
{

}
