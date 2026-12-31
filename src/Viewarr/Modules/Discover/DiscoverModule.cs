using Microsoft.Extensions.Options;
using Refit;
using Viewarr.Extensions;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Options;
using Viewarr.Modules.Discover.Services;
using Viewarr.Persistance;

namespace Viewarr.Modules.Discover;

public sealed class DiscoverModule : IModule
{
    public static void AddModule(IHostApplicationBuilder builder)
    {
        builder.Services.Configure<DiscoverConfig>(builder.Configuration.GetSection(DiscoverConfig.ConfigSection));

        builder.Services
            .AddTransient<ITmdbClient.Auth>()
            .AddRefitGeneratedClient<ITmdbClient>(TmdbClientContext.Default).ConfigureHttpClient(x => x.BaseAddress = new Uri("https+http://Tmdb"))
            .AddServiceDiscovery()
            .AddHttpMessageHandler<ITmdbClient.Auth>()
            .ConfigurePrimaryHttpMessageHandler(sp => sp.UseProxy(x => x.GetRequiredService<IOptions<DiscoverConfig>>().Value.Tmdb.Proxy));

        builder.Services
            .AddTransient<ISonarrClient.Server>()
            .AddRefitGeneratedClient<ISonarrClient>(SonarrClientContext.Default)
            .ConfigureHttpClient(x => x.BaseAddress = new Uri("https+http://Sonarr"))
            .AddHttpMessageHandler<ISonarrClient.Server>()
            .ConfigurePrimaryHttpMessageHandler(sp => sp.UseProxy(x => x.GetRequiredService<IOptions<DiscoverConfig>>().Value.Sonarr.Proxy));

        builder.Services
            .AddScoped<TmdbService>()
            .AddScoped<SonarrService>()
            .AddScoped<IDiscoverDbContext>(x => x.GetRequiredService<ViewarrDbContext>());
    }
}