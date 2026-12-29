using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed class GetWatchlistEndpoint(IDiscoverDbContext dbContext, TmdbWatchlist tmdb)
    : EndpointWithoutRequest<List<WatchlistItem>>
{
    public override void Configure()
    {
        Get("/watchlist");
        Group<DiscoveryGroup>();
    }

    public override async Task<List<WatchlistItem>> ExecuteAsync(CancellationToken ct)
    {
        var entries = await dbContext.Watchlists
            .AsNoTracking()
            .OrderBy(x => x.AddedDate)
            .ThenBy(x => x.TmdbId)
            .ToListAsync(ct);

        if (entries.Count == 0) return [];

        var items = (await tmdb.All(ct)).ToDictionary(x => (x.Type, x.Id));

        return [..entries.Select(x => items.GetValueOrDefault((x.Type, x.TmdbId))).OfType<WatchlistItem>()];
    }
}