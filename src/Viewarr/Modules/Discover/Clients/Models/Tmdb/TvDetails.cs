using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record TvDetails(
    int Id,
    string Name,
    [property: JsonPropertyName("original_name")]
    string? OriginalName,
    string? Overview,
    string? Tagline,
    string? Status,
    [property: JsonPropertyName("first_air_date")]
    string? FirstAirDate,
    [property: JsonPropertyName("backdrop_path")]
    string? BackdropPath,
    [property: JsonPropertyName("poster_path")]
    string? PosterPath,
    [property: JsonPropertyName("original_language")]
    string? OriginalLanguage,
    [property: JsonPropertyName("vote_average")]
    double VoteAverage,
    [property: JsonPropertyName("vote_count")]
    int VoteCount,
    [property: JsonPropertyName("number_of_seasons")]
    int NumberOfSeasons,
    [property: JsonPropertyName("number_of_episodes")]
    int NumberOfEpisodes,
    List<Genre> Genres,
    List<TvSeason> Seasons);
