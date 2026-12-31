using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Requests;

public sealed class RemoveMediaRequestEndpoint(IDiscoverDbContext dbContext, TmdbService tmdb)
    : Endpoint<RemoveMediaRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Delete("/requests/media/{Type}/{TmdbId}");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(RemoveMediaRequest req, CancellationToken ct)
    {
        var request = await dbContext.MediaRequests.FirstOrDefaultAsync(
            x => x.TmdbId == req.TmdbId && x.Type == req.Type && x.Service.Name == req.Service, ct);

        if (request is null) return TypedResults.NotFound();

        if (req.Season is { } season)
        {
            // Removing a season that was never requested leaves the request as it is
            if (!request.Seasons.Remove(season)) return TypedResults.NoContent();

            if (request.Seasons.Count == 0) dbContext.MediaRequests.Remove(request);
        }
        else
        {
            dbContext.MediaRequests.Remove(request);
        }

        await dbContext.SaveChangesAsync(ct);
        tmdb.ClearDetails(req.Type, req.TmdbId);

        return TypedResults.NoContent();
    }
}
