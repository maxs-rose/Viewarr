using System.Text.Json.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record Genres([property: JsonPropertyName("genres")] List<Genre> Items);

public sealed record Genre(int Id, string Name);