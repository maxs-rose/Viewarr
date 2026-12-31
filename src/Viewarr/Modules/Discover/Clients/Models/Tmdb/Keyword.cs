namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record Keyword(int Id, string Name);

public sealed record TvKeywords(List<Keyword> Results);