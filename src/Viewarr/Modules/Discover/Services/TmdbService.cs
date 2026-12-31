using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Refit;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Endpoints.Tmdb;
using Viewarr.Modules.Discover.Mappers;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Services;

public sealed class TmdbService(
    IDiscoverDbContext dbContext,
    IMemoryCache cache,
    ITmdbClient client)
{
    public Task<List<Genre>?> Genres(MediaType type, CancellationToken ct)
    {
        return GetOrCache(
            GenresKey(type),
            static (state, ct) => state.client.Generes(state.type, ct),
            static (_, x, _) => Task.FromResult(new List<Genre>(x.Items)),
            (type, client),
            ct
        );
    }

    public async Task<bool?> WatchlistAdd(MediaType type, int id, int? season, CancellationToken ct)
    {
        Watchlist? watchlist = null;

        if (await dbContext.Watchlists.AnyAsync(x => x.Type == type && x.TmdbId == id, ct))
        {
            watchlist = await dbContext.Watchlists.SingleAsync(x => x.Type == type && x.TmdbId == id, ct);

            watchlist.Seasons = season is not null ? new List<int>(new HashSet<int>([season.Value, ..watchlist.Seasons])) : [];
        }
        else
        {
            var details = await client.GetDetails(type, id, ct);

            watchlist = details switch
            {
                IApiResponse<TvDetails> { StatusCode: HttpStatusCode.OK, Content: { } tv } => new Watchlist
                {
                    Type = type,
                    TmdbId = id,
                    Title = tv.Name,
                    PosterPath = tv.PosterPath,
                    Seasons = season.HasValue ? [season.Value] : [],
                    AddedDate = DateTime.UtcNow
                },
                IApiResponse<MovieDetails> { StatusCode: HttpStatusCode.OK, Content: { } movie } => new Watchlist
                {
                    Type = type,
                    TmdbId = id,
                    Title = movie.Title,
                    PosterPath = movie.PosterPath,
                    Seasons = [],
                    AddedDate = DateTime.UtcNow
                },
                _ => null
            };

            if (watchlist is not null)
                dbContext.Watchlists.Add(watchlist);
        }

        if (watchlist is null)
            return null;

        var change = await dbContext.SaveChangesAsync(ct) > 0;

        if (change)
            cache.Remove(DetailKey(type, id));

        return change;
    }

    public async Task<bool> WatchlistRemove(MediaType type, int id, int? season, CancellationToken ct)
    {
        if (!await dbContext.Watchlists.AnyAsync(x => x.Type == type && x.TmdbId == id, ct))
            return false;

        var watch = await dbContext.Watchlists.SingleAsync(x => x.Type == type && x.TmdbId == id, ct);

        if (season.HasValue)
        {
            var seasons = new HashSet<int>(watch.Seasons);
            seasons.Remove(season.Value);

            if (seasons.Count == 0)
                dbContext.Watchlists.Remove(watch);
            else
                watch.Seasons = new List<int>(seasons);
        }
        else
        {
            dbContext.Watchlists.Remove(watch);
        }

        var removed = !season.HasValue || watch.Seasons.All(x => x == season.Value);
        if (removed)
            dbContext.Watchlists.Remove(watch);

        await dbContext.SaveChangesAsync(ct);

        cache.Remove(DetailKey(type, id));

        return true;
    }

    public Task<MediaDetails?> GetDetails(MediaType type, int id, CancellationToken ct)
    {
        return GetOrCache(
            DetailKey(type, id),
            static async (state, ct) => (IApiResponse<object>)(state.type switch
            {
                MediaType.Tv => await state.client.DetailsTv(state.id, ct),
                MediaType.Movie => await state.client.DetailsMovie(state.id, ct),
                _ => throw new ArgumentOutOfRangeException()
            }),
            static async (state, x, ct) =>
            {
                var watchlist = await state.dbContext.Watchlists.Where(w => w.Type == state.type && w.TmdbId == state.id).FirstOrDefaultAsync(ct);
                var requests = await state.dbContext.MediaRequests.AsNoTracking().Where(r => r.Type == state.type && r.TmdbId == state.id).ToListAsync(ct);

                return (MediaDetails)(x switch
                {
                    TvDetails tv => tv.ToResponse(watchlist, requests),
                    MovieDetails movie => movie.ToResponse(watchlist, requests),
                    _ => throw new ArgumentOutOfRangeException(nameof(x), x, null)
                });
            },
            (type, id, client, dbContext),
            ct);
    }

    public void ClearDetails(MediaType type, int id)
    {
        cache.Remove(DetailKey(type, id));
    }

    private async Task<R?> GetOrCache<T, R, S>(
        string key,
        Func<S, CancellationToken, Task<T>> request,
        Func<S, T, CancellationToken, Task<R>> map,
        S state,
        CancellationToken ct)
    {
        if (cache.TryGetValue<R?>(key, out var result) && result is not null)
            return result;

        var res = await request(state, ct);

        var mapped = await map(state, res, ct);

        cache.Set(key, mapped, TimeSpan.FromMinutes(5));
        return mapped;
    }

    private async Task<R?> GetOrCache<T, R, S>(
        string key,
        Func<S, CancellationToken, Task<IApiResponse<T>>> request,
        Func<S, T, CancellationToken, Task<R>> map,
        S state,
        CancellationToken ct)
    {
        if (cache.TryGetValue<R?>(key, out var result) && result is not null)
            return result;

        var res = await request(state, ct);

        if (res.StatusCode == HttpStatusCode.NotFound || res.Content is null) return default;

        var mapped = await map(state, res.Content, ct);

        cache.Set(key, mapped, TimeSpan.FromMinutes(5));
        return mapped;
    }

    private static string GenresKey(MediaType type)
    {
        return $"tmdb-genres-{type}";
    }

    private static string DetailKey(MediaType type, int id)
    {
        return $"tmdb-details-{type}-{id}";
    }
}