using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed class WatchlistAddEndpoint(IDiscoverDbContext dbContext, IMemoryCache cache, TmdbWatchlist tmdb) : Endpoint<AddToWatchlistRequest, Results<Accepted, NoContent>>
{
    public override void Configure()
    {
        Post("/watchlist");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Accepted, NoContent>> ExecuteAsync(AddToWatchlistRequest req, CancellationToken ct)
    {
        if (await dbContext.Watchlists.AnyAsync(x => x.Type == req.Type && x.TmdbId == req.Id, ct))
        {
            var watch = await dbContext.Watchlists.SingleAsync(x => x.Type == req.Type && x.TmdbId == req.Id, ct);

            watch.Seasons = req.Season is not null ? new List<int>(new HashSet<int>([req.Season.Value, ..watch.Seasons])) : [];
        }
        else
        {
            if (!await tmdb.Set(req.Type, req.Id, true, ct))
                ThrowError("TMDB did not accept the watchlist change", StatusCodes.Status502BadGateway);

            dbContext.Watchlists.Add(new Persistance.Models.Watchlist
            {
                Type = req.Type,
                TmdbId = req.Id,
                Seasons = req.Season.HasValue ? [req.Season.Value] : [],
                AddedDate = DateTime.UtcNow
            });
        }

        var change = await dbContext.SaveChangesAsync(ct) > 0;

        if (change)
            cache.Remove($"tmdb-details-{req.Type}-{req.Id}");

        return change ? TypedResults.Accepted((string?)null) : TypedResults.NoContent();
    }
}