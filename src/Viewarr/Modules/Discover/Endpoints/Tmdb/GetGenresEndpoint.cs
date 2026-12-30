using FastEndpoints;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public enum MediaType
{
    Tv,
    Movie
}

public sealed record GenreRequest([property: RouteParam] MediaType Type);

public sealed class GetGenresEndpoint(TmdbService service) : Endpoint<GenreRequest, List<Genre>>
{
    public override void Configure()
    {
        Get("/tmdb/genres/{Type}");
        Group<DiscoveryGroup>();
    }

    public override async Task<List<Genre>> ExecuteAsync(GenreRequest req, CancellationToken ct)
    {
        return await service.Genres(req.Type, ct) ?? [];
    }
}