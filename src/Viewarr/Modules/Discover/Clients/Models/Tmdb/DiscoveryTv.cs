using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record DiscoveryTv(
    int Id,
    string Name,
    [property: JsonPropertyName("first_air_date")]
    string FirstAirDate,
    [property: JsonPropertyName("backdrop_path")]
    string BackdropPath,
    [property: JsonPropertyName("poster_path")]
    string PosterPath);