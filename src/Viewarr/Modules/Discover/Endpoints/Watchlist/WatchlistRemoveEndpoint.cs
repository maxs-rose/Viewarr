using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed class WatchlistRemoveEndpoint(TmdbService service) : Endpoint<RemoveFromWatchlistRequest, Results<Accepted, NoContent>>
{
    public override void Configure()
    {
        Delete("/watchlist/{Type}/{Id}");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Accepted, NoContent>> ExecuteAsync(RemoveFromWatchlistRequest req, CancellationToken ct)
    {
        return await service.WatchlistRemove(req.Type, req.Id, req.Season, ct) switch
        {
            true => TypedResults.Accepted((string?)null),
            false => TypedResults.NoContent()
        };
    }
}