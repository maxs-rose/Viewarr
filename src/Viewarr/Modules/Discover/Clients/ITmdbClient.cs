using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Refit;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Endpoints.Tmdb;
using Viewarr.Modules.Discover.Options;

namespace Viewarr.Modules.Discover.Clients;

public interface ITmdbClient
{
    [Get("/3/authentication")]
    Task<IApiResponse<AuthenticationResult>> Authenticate(CancellationToken ct);

    Task<Genres> Generes(MediaType type, CancellationToken ct)
    {
        return type switch
        {
            MediaType.Tv => GenresTv(ct),
            MediaType.Movie => GenresMovie(ct),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    [Get("/3/genre/tv/list")]
    Task<Genres> GenresTv(CancellationToken ct);

    [Get("/3/genre/movie/list")]
    Task<Genres> GenresMovie(CancellationToken ct);

    public async Task<DetailResponse> GetDetails(MediaType type, int id, CancellationToken ct)
    {
        return type switch
        {
            MediaType.Tv => await DetailsTv(id, ct),
            MediaType.Movie => await DetailsMovie(id, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    [Get("/3/tv/{id}")]
    Task<IApiResponse<TvDetails>> DetailsTv(int id, CancellationToken ct);

    [Get("/3/tv/{id}/keywords")]
    Task<IApiResponse<TvKeywords>> KeywordsTv(int id, CancellationToken ct);

    [Get("/3/tv/{id}/season/{season}")]
    Task<IApiResponse<TvSeasonDetails>> SeasonTv(int id, int season, CancellationToken ct);

    [Get("/3/movie/{id}")]
    Task<IApiResponse<MovieDetails>> DetailsMovie(int id, CancellationToken ct);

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
[JsonSerializable(typeof(TvKeywords))]
[JsonSerializable(typeof(MovieDetails))]
[JsonSerializable(typeof(WatchlistChange))]
[JsonSerializable(typeof(PaginatedResponse<Keyword>))]
internal sealed partial class TmdbClientContext : JsonSerializerContext;