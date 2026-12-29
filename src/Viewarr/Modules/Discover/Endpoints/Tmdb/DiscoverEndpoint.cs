using FastEndpoints;
using Microsoft.Extensions.Caching.Memory;
using Refit;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Requests;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

/// <summary>Searches TMDB when there is a query, and otherwise discovers with the filters.</summary>
public abstract class DiscoverEndpoint<TRequest, TResult, TResponse>(IMemoryCache cache, ITmdbClient client)
    : Endpoint<TRequest, Viewarr.Contracts.Response.PaginatedResponse<TResponse>>
    where TRequest : DiscoverRequest
{
    protected ITmdbClient Client => client;

    public override Task<Viewarr.Contracts.Response.PaginatedResponse<TResponse>> ExecuteAsync(TRequest req, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(req.Query))
            return Search(req, ct);

        return Discover(req, ct);
    }

    protected abstract Task<Viewarr.Contracts.Response.PaginatedResponse<TResponse>> Search(TRequest req, CancellationToken ct);

    protected abstract Task<Viewarr.Contracts.Response.PaginatedResponse<TResponse>> Discover(TRequest req, CancellationToken ct);

    protected abstract List<TResponse> ToResponses(List<TResult> results);

    /// <summary>Only a year can be searched by, so the dates count when both are in the same one.</summary>
    protected static int? SearchYear(TRequest req)
    {
        return req.From is { } from && req.To is { } to && from.Year == to.Year ? from.Year : null;
    }

    protected async Task<Viewarr.Contracts.Response.PaginatedResponse<TResponse>> CachedPage(
        object query,
        Func<Task<IApiResponse<PaginatedResponse<TResult>>>> load)
    {
        if (cache.TryGetValue(query, out Viewarr.Contracts.Response.PaginatedResponse<TResponse>? cached) && cached is not null)
            return cached;

        var res = await load();

        if (res.Content is null) throw new BadHttpRequestException("Failed to get page from TMDB");

        var page = Viewarr.Contracts.Response.PaginatedResponse<TResponse>.Build(
            ToResponses(res.Content.Results),
            res.Content.Page,
            res.Content.Results.Count,
            res.Content.TotalPages,
            res.Content.TotalResults);

        if (res.Content.Results.Count > 0)
            cache.Set(query, page, TimeSpan.FromMinutes(5));

        return page;
    }

    protected static string? AnyOf(IEnumerable<int>? ids)
    {
        var joined = string.Join('|', ids ?? []);
        return joined.Length > 0 ? joined : null;
    }

    protected async Task<List<int>> KeywordIds(string[] names, CancellationToken ct)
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
