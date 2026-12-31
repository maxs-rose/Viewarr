using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Requests;

public sealed class GetMediaRequestsEndpoint(IDiscoverDbContext dbContext)
    : EndpointWithoutRequest<List<WatchlistItem>>
{
    public override void Configure()
    {
        Get("/requests/media");
        Group<DiscoveryGroup>();
    }

    public override Task<List<WatchlistItem>> ExecuteAsync(CancellationToken ct)
    {
        return dbContext.MediaRequests
            .AsNoTracking()
            .OrderBy(x => x.AddedDate)
            .ThenBy(x => x.TmdbId)
            .Select(x => new WatchlistItem(x.Type, x.TmdbId, x.Title, x.ReleaseDate, x.PosterPath))
            .ToListAsync(ct);
    }
}
