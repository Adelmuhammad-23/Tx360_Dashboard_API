using System.Threading.Tasks;

namespace Tx360_Dashboard_API.Data;

public interface ITx360_Dashboard_APIDbSchemaMigrator
{
    Task MigrateAsync();
}
