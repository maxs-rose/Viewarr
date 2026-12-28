using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record PaginatedResponse<T>(int Page, int TotalPages, int TotalResults, List<T> Results);

public sealed record AuthenticationResult(
    bool Success,
    [property: JsonPropertyName("status_code")]
    int StatusCode,
    [property: JsonPropertyName("status_message")]
    string Message
);