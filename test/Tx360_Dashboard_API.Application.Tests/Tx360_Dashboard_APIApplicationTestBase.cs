using Volo.Abp.Modularity;

namespace Tx360_Dashboard_API;

public abstract class Tx360_Dashboard_APIApplicationTestBase<TStartupModule> : Tx360_Dashboard_APITestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
