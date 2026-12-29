using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Refit;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Options;

namespace Viewarr.Modules.Discover.Clients;

public interface ITmdbClient
{
    [Get("/3/authentication")]
    Task<IApiResponse<AuthenticationResult>> Authenticate(CancellationToken ct);

    [Get("/3/genre/tv/list")]
    Task<Genres> GenresTv(CancellationToken ct);

    [Get("/3/genre/movie/list")]
    Task<Genres> GenresMovie(CancellationToken ct);

    [Get("/3/tv/{id}")]
    Task<IApiResponse<TvDetails>> DetailsTv(int id, CancellationToken ct);

    [Get("/3/tv/{id}/season/{season}")]
    Task<IApiResponse<TvSeasonDetails>> SeasonTv(int id, int season, CancellationToken ct);

    [Get("/3/movie/{id}")]
    Task<IApiResponse<MovieDetails>> DetailsMovie(int id, CancellationToken ct);

    [Get("/3/account/{accountId}/watchlist/movies")]
    Task<PaginatedResponse<DiscoveryMovie>> WatchlistMovies(int accountId, [AliasAs("session_id")] string sessionId, int page, CancellationToken ct);

    [Get("/3/account/{accountId}/watchlist/tv")]
    Task<PaginatedResponse<DiscoveryTv>> WatchlistTv(int accountId, [AliasAs("session_id")] string sessionId, int page, CancellationToken ct);

    [Post("/3/account/{accountId}/watchlist")]
    Task<IApiResponse> ChangeWatchlist(int accountId, [AliasAs("session_id")] [Query] string sessionId, [Body] WatchlistChange change, CancellationToken ct);

    [Get("/3/search/keyword")]
    Task<PaginatedResponse<Keyword>> SearchKeyword(string query, CancellationToken ct);

    [Get("/3/search/movie")]
    Task<IApiResponse<PaginatedResponse<DiscoveryMovie>>> SearchMovie([Query] SearchMovieQuery query, CancellationToken ct);

    [Get("/3/discover/movie")]
    Task<IApiResponse<PaginatedResponse<DiscoveryMovie>>> DiscoverMovie([Query] DiscoveryMovieQuery query, CancellationToken ct);

    [Get("/3/search/tv")]
    Task<IApiResponse<PaginatedResponse<DiscoveryTv>>> SearchTv([Query] SearchTvQuery query, CancellationToken ct);

    [Get("/3/discover/tv")]
    Task<IApiResponse<PaginatedResponse<DiscoveryTv>>> DiscoverTv([Query] DiscoveryTvQuery query, CancellationToken ct);

    internal sealed class Auth(IOptions<DiscoverConfig> options) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.Value.Tmdb.ApiKey);

            return base.SendAsync(request, cancellationToken);
        }
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(AuthenticationResult))]
[JsonSerializable(typeof(PaginatedResponse<DiscoveryTv>))]
[JsonSerializable(typeof(PaginatedResponse<DiscoveryMovie>))]
[JsonSerializable(typeof(Genres))]
[JsonSerializable(typeof(TvDetails))]
[JsonSerializable(typeof(TvSeasonDetails))]
[JsonSerializable(typeof(MovieDetails))]
[JsonSerializable(typeof(WatchlistChange))]
[JsonSerializable(typeof(PaginatedResponse<Keyword>))]
internal sealed partial class TmdbClientContext : JsonSerializerContext;