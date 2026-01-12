using Volo.Abp.Modularity;

namespace Tx360_Dashboard_API;

/* Inherit from this class for your domain layer tests. */
public abstract class Tx360_Dashboard_APIDomainTestBase<TStartupModule> : Tx360_Dashboard_APITestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
