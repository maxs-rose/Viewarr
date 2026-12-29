using FastEndpoints;
using Microsoft.Extensions.Caching.Memory;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public enum MediaType
{
    Tv,
    Movie
}

public sealed record GenreRequest([property: RouteParam] MediaType Type);

public sealed class GetGenresEndpoint(IMemoryCache cache, ITmdbClient client) : Endpoint<GenreRequest, List<Genre>>
{
    public override void Configure()
    {
        Get("/tmdb/genres/{Type}");
        Group<DiscoveryGroup>();
    }

    public override async Task<List<Genre>> ExecuteAsync(GenreRequest req, CancellationToken ct)
    {
        var key = $"tmdb-genres-{req.Type}";

        if (cache.TryGetValue(key, out List<Genre>? cached) && cached is not null)
            return cached;

        var genres = req.Type switch
        {
            MediaType.Tv => await client.GenresTv(ct),
            MediaType.Movie => await client.GenresMovie(ct),
            _ => throw new ArgumentOutOfRangeException()
        };
        var items = genres?.Items;

        if (items is not { Count: > 0 })
            return [];

        cache.Set(key, items, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
        });
        return items;
    }
}