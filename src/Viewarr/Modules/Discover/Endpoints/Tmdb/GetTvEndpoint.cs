using Microsoft.Extensions.Caching.Memory;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;
using PaginatedResponse = Viewarr.Contracts.Response.PaginatedResponse<Viewarr.Modules.Discover.Contracts.Responses.TvResponse>;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed class GetTvEndpoint(IMemoryCache cache, ITmdbClient client)
    : DiscoverEndpoint<DiscoverTvRequest, DiscoveryTv, TvResponse>(cache, client)
{
    public override void Configure()
    {
        Get("/tmdb/search/tv");
        Group<DiscoveryGroup>();
    }

    protected override List<TvResponse> ToResponses(List<DiscoveryTv> results)
    {
        return results.ToResponses();
    }

    protected override async Task<PaginatedResponse> Search(DiscoverTvRequest req, CancellationToken ct)
    {
        var query = req.ToSearchQuery(SearchYear(req));

        return await CachedPage(query, () => Client.SearchTv(query, ct));
    }

    protected override async Task<PaginatedResponse> Discover(DiscoverTvRequest req, CancellationToken ct)
    {
        var keywords = await KeywordIds(req.Keywords ?? [], ct);
        var excludeKeywords = await KeywordIds(req.ExcludeKeywords ?? [], ct);

        if (req.Keywords is { Length: > 0 } && keywords.Count == 0)
            return PaginatedResponse.Build([], req.Page, 0, 0, 0);

        var query = req.ToQuery(
            AnyOf(req.Genres),
            AnyOf([10767]),
            AnyOf(req.Status?.Select(x => (int)x)),
            AnyOf(keywords),
            excludeKeywords.Count > 0 ? string.Join(',', excludeKeywords) : null,
            AnyOf(req.Providers),
            req.Providers is { Length: > 0 } ? req.Region.ToString() : null);

        return await CachedPage(query, () => Client.DiscoverTv(query, ct));
    }
}