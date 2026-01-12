using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tx360_Dashboard_API.Data;
using Volo.Abp.DependencyInjection;

namespace Tx360_Dashboard_API.EntityFrameworkCore;

public class EntityFrameworkCoreTx360_Dashboard_APIDbSchemaMigrator
    : ITx360_Dashboard_APIDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreTx360_Dashboard_APIDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the Tx360_Dashboard_APIDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<Tx360_Dashboard_APIDbContext>()
            .Database
            .MigrateAsync();
    }
}
