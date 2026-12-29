using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Viewarr.Modules.Discover.Endpoints.Tmdb;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed record RemoveFromWatchlistRequest([property: RouteParam] MediaType Type, [property: RouteParam] int Id)
{
    [QueryParam]
    public int? Season { get; set; }
}

public sealed class WatchlistRemoveEndpoint(IDiscoverDbContext dbContext, IMemoryCache cache) : Endpoint<RemoveFromWatchlistRequest, Results<Accepted, NoContent>>
{
    public override void Configure()
    {
        Delete("/watchlist/{Type}/{Id}");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Accepted, NoContent>> ExecuteAsync(RemoveFromWatchlistRequest req, CancellationToken ct)
    {
        if (!await dbContext.Watchlists.AnyAsync(x => x.Type == req.Type && x.TmdbId == req.Id, ct))
            return TypedResults.NoContent();

        var watch = await dbContext.Watchlists.SingleAsync(x => x.Type == req.Type && x.TmdbId == req.Id, ct);

        if (req.Season.HasValue)
        {
            var seasons = new HashSet<int>(watch.Seasons);
            seasons.Remove(req.Season.Value);

            if (seasons.Count == 0)
                dbContext.Watchlists.Remove(watch);
            else
                watch.Seasons = new List<int>(seasons);
        }
        else
        {
            dbContext.Watchlists.Remove(watch);
        }

        await dbContext.SaveChangesAsync(ct);

        cache.Remove($"tmdb-details-{req.Type}-{req.Id}");

        return TypedResults.Accepted((string?)null);
    }
}