using FastEndpoints;
using Microsoft.Extensions.Caching.Memory;
using Viewarr.Contracts.Response;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed class GetTvEndpoint(IMemoryCache cache, ITmdbClient client) : Endpoint<DiscoverTvRequest, PaginatedResponse<TvResponse>>
{
    public override void Configure()
    {
        Get("/tmdb/search/tv");
        Group<DiscoveryGroup>();
    }

    public override async Task<PaginatedResponse<TvResponse>> ExecuteAsync(DiscoverTvRequest req, CancellationToken ct)
    {
        var keywords = await KeywordIds(req.Keywords ?? [], ct);
        var excludeKeywords = await KeywordIds(req.ExcludeKeywords ?? [], ct);

        if (req.Keywords is { Length: > 0 } && keywords.Count == 0)
            return PaginatedResponse<TvResponse>.Build([], req.Page, 0, 0, 0);

        var query = req.ToQuery(
            AnyOf(req.Genres),
            AnyOf(req.Status?.Select(x => (int)x)),
            AnyOf(keywords),
            excludeKeywords.Count > 0 ? string.Join(',', excludeKeywords) : null,
            AnyOf(req.Providers),
            req.Providers is { Length: > 0 } ? req.Region.ToString() : null);

        var res = await client.DiscoverTv(query, ct);

        if (res.Content is null) throw new BadHttpRequestException("Failed to get page from TMDB");

        return PaginatedResponse<TvResponse>.Build(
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