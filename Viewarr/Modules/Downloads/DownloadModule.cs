using Aria2;
using FastEndpoints;
using Microsoft.Extensions.Options;
using Viewarr.Modules.Downloads.Jobs;
using Viewarr.Modules.Downloads.Options;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads;

public sealed class DownloadModule : IModule
{
    public static void AddModule(IHostApplicationBuilder builder)
    {
        builder.Services.Configure<DownloadConfig>(builder.Configuration.GetSection(DownloadConfig.ConfigSection));

        builder.Services
            .AddSingleton<Aria2Lib>(x => new Aria2Lib(logger: x.GetRequiredService<ILogger<Aria2Lib>>(), excludedExtensions: x.GetRequiredService<IOptions<DownloadConfig>>().Value.ExcludedExtensions))
            .AddScoped<DownloadManager>();
    }

    public static void ConfigureJobQueues(JobQueueOptions options)
    {
        options.LimitsFor<DownloadCommand>(40, Timeout.InfiniteTimeSpan);
    }
}