using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record WatchlistChange(
    [property: JsonPropertyName("media_type")]
    string MediaType,
    [property: JsonPropertyName("media_id")]
    int MediaId,
    bool Watchlist);