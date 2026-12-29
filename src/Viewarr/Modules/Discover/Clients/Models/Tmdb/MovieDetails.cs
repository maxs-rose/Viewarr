using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record MovieDetails(
    int Id,
    string Title,
    [property: JsonPropertyName("original_title")]
    string? OriginalTitle,
    string? Overview,
    string? Tagline,
    string? Status,
    [property: JsonPropertyName("release_date")]
    string? ReleaseDate,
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
    int? Runtime,
    List<Genre> Genres);
