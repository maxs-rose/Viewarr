using FastEndpoints;
using Microsoft.Extensions.Caching.Memory;
using Refit;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Mappers;
using PaginatedResponse = Viewarr.Contracts.Response.PaginatedResponse<Viewarr.Modules.Discover.Contracts.Responses.TvResponse>;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed class GetTvEndpoint(IMemoryCache cache, ITmdbClient client) : Endpoint<DiscoverTvRequest, PaginatedResponse>
{
    public override void Configure()
    {
        Get("/tmdb/search/tv");
        Group<DiscoveryGroup>();
    }

    public override Task<PaginatedResponse> ExecuteAsync(DiscoverTvRequest req, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(req.Query))
            return Search(req, ct);

        return Discover(req, ct);
    }

    private async Task<PaginatedResponse> Search(DiscoverTvRequest req, CancellationToken ct)
    {
        int? year = req.From is { } from && req.To is { } to && from.Year == to.Year ? from.Year : null;

        return ToPage(await client.SearchTv(req.ToSearchQuery(year), ct));
    }

    private async Task<PaginatedResponse> Discover(DiscoverTvRequest req, CancellationToken ct)
    {
        var keywords = await KeywordIds(req.Keywords ?? [], ct);
        var excludeKeywords = await KeywordIds(req.ExcludeKeywords ?? [], ct);

        if (req.Keywords is { Length: > 0 } && keywords.Count == 0)
            return PaginatedResponse.Build([], req.Page, 0, 0, 0);

        var query = req.ToQuery(
            AnyOf(req.Genres),
            AnyOf(req.Status?.Select(x => (int)x)),
            AnyOf(keywords),
            excludeKeywords.Count > 0 ? string.Join(',', excludeKeywords) : null,
            AnyOf(req.Providers),
            req.Providers is { Length: > 0 } ? req.Region.ToString() : null);

        return ToPage(await client.DiscoverTv(query, ct));
    }

    private static PaginatedResponse ToPage(IApiResponse<PaginatedResponse<DiscoveryTv>> res)
    {
        if (res.Content is null) throw new BadHttpRequestException("Failed to get page from TMDB");

        return PaginatedResponse.Build(
            res.Content.Results.ToResponses(),
            res.Content.Page,
            res.Content.Results.Count,
            res.Content.TotalPages,
            res.Content.TotalResults);
    }

    private static string? AnyOf(IEnumerable<int>? ids)
    {
        var joined = string.Join('|', ids ?? []);
        return joined.Length > 0 ? joined : null;
    }

    private async Task<List<int>> KeywordIds(string[] names, CancellationToken ct)
    {
        var ids = new List<int>();

        foreach (var name in names)
        {
            var found = await Cached(
                $"tmdb-keyword-{name.ToLowerInvariant()}",
                async () => (await client.SearchKeyword(name, ct)).Results);
            var keyword = found.Find(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (keyword is not null) ids.Add(keyword.Id);
        }

        return ids;
    }

    private async Task<List<T>> Cached<T>(string key, Func<Task<List<T>>> load)
    {
        if (cache.TryGetValue(key, out List<T>? cached) && cached is not null)
            return cached;

        var items = await load();

        if (items is { Count: > 0 })
            cache.Set(key, items, TimeSpan.FromDays(1));

        return items ?? [];
    }
}