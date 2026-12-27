using Microsoft.EntityFrameworkCore;

namespace Viewarr.Persistance;

internal sealed class DatabaseMigrationService(IDbContextFactory<ViewarrDbContext> contextFactory, IConfiguration configuration) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (configuration.GetValue<bool>("export-openapi-docs")) return;

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

        // The in-memory provider has no schema to migrate.
        if (!db.Database.IsRelational()) return;

        await db.Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}