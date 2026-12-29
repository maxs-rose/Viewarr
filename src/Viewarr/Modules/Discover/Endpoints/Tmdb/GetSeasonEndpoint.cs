using System.Net;
using FastEndpoints;
using Microsoft.Extensions.Caching.Memory;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed record SeasonRequest(
    [property: RouteParam] int Id,
    [property: RouteParam] int Season);

public sealed class GetSeasonEndpoint(IMemoryCache cache, ITmdbClient client)
    : Endpoint<SeasonRequest, List<EpisodeResponse>>
{
    public override void Configure()
    {
        Get("/tmdb/tv/{Id:int}/seasons/{Season:int}");
        Group<DiscoveryGroup>();
    }

    public override async Task HandleAsync(SeasonRequest req, CancellationToken ct)
    {
        var key = $"tmdb-season-{req.Id}-{req.Season}";

        if (cache.TryGetValue(key, out List<EpisodeResponse>? cached) && cached is not null)
        {
            await Send.OkAsync(cached, ct);
            return;
        }

        var res = await client.SeasonTv(req.Id, req.Season, ct);

        if (res.StatusCode == HttpStatusCode.NotFound)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        if (res.Content is null) throw new BadHttpRequestException("Failed to get season from TMDB");

        var episodes = res.Content.Episodes.ToResponses();

        cache.Set(key, episodes, TimeSpan.FromMinutes(5));
        await Send.OkAsync(episodes, ct);
    }
}
