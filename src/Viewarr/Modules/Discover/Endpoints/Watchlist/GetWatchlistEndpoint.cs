using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed class GetWatchlistEndpoint(IDiscoverDbContext dbContext)
    : EndpointWithoutRequest<List<WatchlistItem>>
{
    public override void Configure()
    {
        Get("/watchlist");
        Group<DiscoveryGroup>();
    }

    public override Task<List<WatchlistItem>> ExecuteAsync(CancellationToken ct)
    {
        return dbContext.Watchlists
            .AsNoTracking()
            .OrderBy(x => x.AddedDate)
            .ThenBy(x => x.TmdbId)
            .ToResponse()
            .ToListAsync(ct);
    }
}