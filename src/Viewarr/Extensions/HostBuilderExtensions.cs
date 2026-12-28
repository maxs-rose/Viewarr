using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Viewarr.Jobs;
using Viewarr.Modules;
using Viewarr.Modules.Discover;
using Viewarr.Modules.Downloads;
using Viewarr.Modules.Downloads.Services;
using Viewarr.Modules.Health;
using Viewarr.Options;
using Viewarr.Persistance;

namespace Viewarr.Extensions;

public static class HostBuilderExtensions
{
    public static IHostApplicationBuilder AddApplication(this IHostApplicationBuilder builder)
    {
        builder.Services.Configure<HttpProxyConfig>(builder.Configuration.GetSection(HttpProxyConfig.ConfigSection));

        switch (builder.Configuration.GetValue<string>("DatabaseProvider"))
        {
            case "SQLite":
                builder.Services.AddDatabase<SqlLiteViewarrDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Database")));
                break;
            case "SqlServer":
                builder.Services.AddDatabase<SqlServerViewarrDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Database"),
                    x => x.MigrationsHistoryTable(HistoryRepository.DefaultTableName, ViewarrDbContext.Schema)));
                break;
            case "Postgres":
                builder.Services.AddDatabase<PostgresViewarrDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Database"),
                    x => x.MigrationsHistoryTable(HistoryRepository.DefaultTableName, ViewarrDbContext.Schema)));
                break;
            case "InMemory":
                builder.Services.AddDatabase<InMemoryViewarrDbContext>(o => o.UseInMemoryDatabase($"Viewarr_{Guid.NewGuid()}"));
                break;
            default:
                throw new ArgumentOutOfRangeException(
                    // ReSharper disable once NotResolvedInText
                    "DatabaseProvider",
                    builder.Configuration.GetValue<string>("DatabaseProvider"),
                    "Valid database providers are: 'SQLite', 'SqlServer', 'Postgres', or 'InMemory'");
        }

        builder.Services
            .AddMemoryCache()
            .AddServiceDiscovery()
            .AddHostedService<DatabaseMigrationService>();

        builder.Services
            .AddScoped<IDownloadManager>(x => x.GetRequiredService<JobStorageProvider>())
            .AddCommandMiddleware(o => o.Register(typeof(TracedJobMiddleware<,>)));

        return builder;
    }

    private static void AddDatabase<T>(this IServiceCollection services, Action<DbContextOptionsBuilder> options) where T : ViewarrDbContext
    {
        services.AddPooledDbContextFactory<T>(options.Invoke);
        services.AddSingleton<IDbContextFactory<ViewarrDbContext>, ViewarrDbContextFactory<T>>();
        services.AddScoped<ViewarrDbContext>(x => x.GetRequiredService<T>());
    }

    public static IHostApplicationBuilder AddModule<T>(this IHostApplicationBuilder builder) where T : IModule
    {
        T.AddModule(builder);

        return builder;
    }

    public static IHostApplicationBuilder AddModules(this IHostApplicationBuilder builder)
    {
        builder.AddModule<HealthModule>();
        builder.AddModule<DownloadModule>();
        builder.AddModule<DiscoverModule>();

        return builder;
    }
}