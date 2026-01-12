using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Tx360_Dashboard_API.Data;

/* This is used if database provider does't define
 * ITx360_Dashboard_APIDbSchemaMigrator implementation.
 */
public class NullTx360_Dashboard_APIDbSchemaMigrator : ITx360_Dashboard_APIDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
