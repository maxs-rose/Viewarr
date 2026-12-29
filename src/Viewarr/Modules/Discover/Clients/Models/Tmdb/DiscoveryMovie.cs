using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record DiscoveryMovie(
    int Id,
    string Title,
    [property: JsonPropertyName("release_date")]
    string? ReleaseDate,
    [property: JsonPropertyName("backdrop_path")]
    string? BackdropPath,
    [property: JsonPropertyName("poster_path")]
    string? PosterPath);
