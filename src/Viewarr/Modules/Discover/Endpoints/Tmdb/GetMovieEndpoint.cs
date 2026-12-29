using Microsoft.Extensions.Caching.Memory;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;
using PaginatedResponse = Viewarr.Contracts.Response.PaginatedResponse<Viewarr.Modules.Discover.Contracts.Responses.MovieResponse>;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed class GetMovieEndpoint(IMemoryCache cache, ITmdbClient client)
    : DiscoverEndpoint<DiscoverMovieRequest, DiscoveryMovie, MovieResponse>(cache, client)
{
    public override void Configure()
    {
        Get("/tmdb/search/movie");
        Group<DiscoveryGroup>();
    }

    protected override List<MovieResponse> ToResponses(List<DiscoveryMovie> results)
    {
        return results.ToResponses();
    }

    protected override async Task<PaginatedResponse> Search(DiscoverMovieRequest req, CancellationToken ct)
    {
        var query = req.ToSearchQuery(SearchYear(req));

        return await CachedPage(query, () => Client.SearchMovie(query, ct));
    }

    protected override async Task<PaginatedResponse> Discover(DiscoverMovieRequest req, CancellationToken ct)
    {
        var keywords = await KeywordIds(req.Keywords ?? [], ct);
        var excludeKeywords = await KeywordIds(req.ExcludeKeywords ?? [], ct);

        if (req.Keywords is { Length: > 0 } && keywords.Count == 0)
            return PaginatedResponse.Build([], req.Page, 0, 0, 0);

        var query = req.ToQuery(
            AnyOf(req.Genres),
            AnyOf(keywords),
            excludeKeywords.Count > 0 ? string.Join(',', excludeKeywords) : null,
            AnyOf(req.Providers),
            req.Providers is { Length: > 0 } ? req.Region.ToString() : null);

        return await CachedPage(query, () => Client.DiscoverMovie(query, ct));
    }
}