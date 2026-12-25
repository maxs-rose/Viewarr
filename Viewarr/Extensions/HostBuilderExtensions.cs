using FastEndpoints;
using Viewarr.Jobs;
using Viewarr.Modules;
using Viewarr.Modules.Downloads;
using Viewarr.Modules.Downloads.Services;
using Viewarr.Modules.Health;

namespace Viewarr.Extensions;

public static class HostBuilderExtensions
{
    public static IHostApplicationBuilder AddApplication(this IHostApplicationBuilder builder)
    {
        builder.Services
            .AddScoped<IDownloadManager>(x => x.GetRequiredService<JobStorageProvider>())
            .AddCommandMiddleware(o => o.Register(typeof(TracedJobMiddleware<,>)));

        return builder;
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

        return builder;
    }
}