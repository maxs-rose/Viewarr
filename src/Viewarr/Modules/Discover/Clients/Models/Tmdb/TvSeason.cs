using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record TvSeason(
    int Id,
    string Name,
    [property: JsonPropertyName("season_number")]
    int SeasonNumber,
    [property: JsonPropertyName("episode_count")]
    int EpisodeCount,
    [property: JsonPropertyName("air_date")]
    string? AirDate);

public sealed record TvSeasonDetails(List<TvEpisode> Episodes);

public sealed record TvEpisode(
    int Id,
    string Name,
    [property: JsonPropertyName("episode_number")]
    int EpisodeNumber,
    string? Overview,
    [property: JsonPropertyName("air_date")]
    string? AirDate,
    int? Runtime,
    [property: JsonPropertyName("still_path")]
    string? StillPath);
