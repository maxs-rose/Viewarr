using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Viewarr.Modules.Discover.Persistance.Models;
using Viewarr.Modules.Discover.Services;
using Viewarr.Persistance.Models;

namespace Viewarr.Persistance;

internal sealed class ViewarrDbContextFactory<T>(IDbContextFactory<T> factory) : IDbContextFactory<ViewarrDbContext> where T : ViewarrDbContext
{
    public ViewarrDbContext CreateDbContext()
    {
        return factory.CreateDbContext();
    }
}

internal sealed class InMemoryViewarrDbContext(DbContextOptions<SqlLiteViewarrDbContext> options) : ViewarrDbContext(options);

internal sealed class SqlLiteViewarrDbContext(DbContextOptions<SqlLiteViewarrDbContext> options) : ViewarrDbContext(options);

internal sealed class SqlServerViewarrDbContext(DbContextOptions<SqlServerViewarrDbContext> options) : ViewarrDbContext(options);

internal sealed class PostgresViewarrDbContext(DbContextOptions<PostgresViewarrDbContext> options) : ViewarrDbContext(options);

public abstract class ViewarrDbContext(DbContextOptions options) : DbContext(options), IDiscoverDbContext
{
    public const string Schema = "viewarr";

    public DbSet<JobRecord> Jobs { get; set; } = default!;

    public DbSet<Watchlist> Watchlists { get; set; } = default!;

    public DbSet<Service> Services { get; set; } = default!;

    public DbSet<MediaRequest> MediaRequests { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<DateTimeConverter>();
        configurationBuilder.Properties<DateTime?>()
            .HaveConversion<NullableDateTimeConverter>();
    }

    private sealed class DateTimeConverter()
        : ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    private sealed class NullableDateTimeConverter()
        : ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue && v.Value.Kind == DateTimeKind.Utc ? v.Value : DateTime.SpecifyKind(v!.Value, DateTimeKind.Utc),
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null);
}