using System.Net;
using FastEndpoints;
using Microsoft.Extensions.Caching.Memory;
using Refit;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed record DetailsRequest(
    [property: RouteParam] MediaType Type,
    [property: RouteParam] int Id);

public sealed class GetDetailsEndpoint(IMemoryCache cache, ITmdbClient client)
    : Endpoint<DetailsRequest, MediaDetails>
{
    public override void Configure()
    {
        Get("/tmdb/{Type}/{Id:int}");
        Group<DiscoveryGroup>();
    }

    public override async Task HandleAsync(DetailsRequest req, CancellationToken ct)
    {
        var key = $"tmdb-details-{req.Type}-{req.Id}";

        if (cache.TryGetValue(key, out MediaDetails? cached) && cached is not null)
        {
            await Send.OkAsync(cached, ct);
            return;
        }

        var details = req.Type switch
        {
            MediaType.Tv => await Load(client.DetailsTv(req.Id, ct), x => x.ToResponse()),
            MediaType.Movie => await Load(client.DetailsMovie(req.Id, ct), x => x.ToResponse()),
            _ => throw new ArgumentOutOfRangeException()
        };

        if (details is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        cache.Set(key, details, TimeSpan.FromMinutes(5));
        await Send.OkAsync(details, ct);
    }

    private static async Task<MediaDetails?> Load<T>(
        Task<IApiResponse<T>> request,
        Func<T, MediaDetails> map) where T : class
    {
        var res = await request;

        if (res.StatusCode == HttpStatusCode.NotFound) return null;

        if (res.Content is null) throw new BadHttpRequestException("Failed to get details from TMDB");

        return map(res.Content);
    }
}
