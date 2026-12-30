using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed class WatchlistAddEndpoint(TmdbService service) : Endpoint<AddToWatchlistRequest, Results<Accepted, NoContent, BadRequest>>
{
    public override void Configure()
    {
        Post("/watchlist");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Accepted, NoContent, BadRequest>> ExecuteAsync(AddToWatchlistRequest req, CancellationToken ct)
    {
        return await service.WatchlistAdd(req.Type, req.Id, req.Season, ct) switch
        {
            true => TypedResults.Accepted((string?)null),
            false => TypedResults.NoContent(),
            null => TypedResults.BadRequest()
        };
    }
}