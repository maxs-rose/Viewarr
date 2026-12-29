using Microsoft.Extensions.Options;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Endpoints.Tmdb;
using Viewarr.Modules.Discover.Mappers;
using Viewarr.Modules.Discover.Options;

namespace Viewarr.Modules.Discover.Services;

public sealed class TmdbWatchlist(ITmdbClient client, IOptions<DiscoverConfig> options)
{
    private TmdbConfig Config => options.Value.Tmdb;

    public async Task<List<WatchlistItem>> All(CancellationToken ct)
    {
        var movies = AllPages(page => client.WatchlistMovies(Config.AccountId, Config.SessionId, page, ct));
        var shows = AllPages(page => client.WatchlistTv(Config.AccountId, Config.SessionId, page, ct));
        await Task.WhenAll(movies, shows);

        return [..(await movies).Select(x => x.ToWatchlistItem()), ..(await shows).Select(x => x.ToWatchlistItem())];
    }

    public async Task<bool> Set(MediaType type, int id, bool listed, CancellationToken ct)
    {
        var change = new WatchlistChange(type.ToString().ToLowerInvariant(), id, listed);
        using var res = await client.ChangeWatchlist(Config.AccountId, Config.SessionId, change, ct);

        return res.IsSuccessStatusCode;
    }

    private static async Task<List<T>> AllPages<T>(Func<int, Task<PaginatedResponse<T>>> load)
    {
        var first = await load(1);
        var items = first.Results;

        for (var page = 2; page <= first.TotalPages; page++)
            items.AddRange((await load(page)).Results);

        return items;
    }
}