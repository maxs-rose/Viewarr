using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Sonarr;

namespace Viewarr.Modules.Discover.Services;

public sealed class SonarrService(IDiscoverDbContext dbContext, ISonarrClient client)
{
    public async Task<bool> IsProfile(string serverName, int id, CancellationToken ct)
    {
        var server = await GetProfiles(serverName, ct);

        return server is not null && server.Any(x => x.Id == id);
    }

    public async Task<List<QualityProfile>?> GetProfiles(string serverName, CancellationToken ct)
    {
        var server = await Service(serverName, ct);

        if (server is null) return null;

        var result = await client.QualityProfiles(server, ct);

        if (result.IsSuccessfulWithContent) return result.Content;

        return null;
    }

    public async Task<List<SeriesLookup>?> Lookup(string serverName, int tmdbId, CancellationToken ct)
    {
        var server = await Service(serverName, ct);
        if (server is null) return null;

        var result = await client.SeriesLookup(server, new SeriesLookupQuery { TmdbId = tmdbId }, ct);

        if (result.IsSuccessfulWithContent) return result.Content;
        return null;
    }

    public async Task<string?> SeriesPath(string serverName, string folder, CancellationToken ct)
    {
        var server = await Service(serverName, ct);
        if (server is null) return null;

        var result = await client.RootFolders(server, ct);
        if (!result.IsSuccessfulWithContent) return null;

        var root = result.Content.FirstOrDefault()?.Path;
        if (root is null) return null;

        // The path is on the Sonarr host, so take the separator from it rather than from this machine
        var separator = root.Contains('\\') ? '\\' : '/';

        return $"{root.TrimEnd(separator)}{separator}{folder}";
    }

    public Task<Persistance.Models.SonarrService?> Service(string name, CancellationToken ct)
    {
        return dbContext.Services.OfType<Persistance.Models.SonarrService>()
            .FirstOrDefaultAsync(x => x.Name == name, ct);
    }
}