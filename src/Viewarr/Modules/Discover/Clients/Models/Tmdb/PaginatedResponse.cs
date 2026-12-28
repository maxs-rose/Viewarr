using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record PaginatedResponse<T>(
    int Page,
    [property: JsonPropertyName("total_pages")]
    int TotalPages,
    [property: JsonPropertyName("total_results")]
    int TotalResults,
    List<T> Results);