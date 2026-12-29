using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Contracts.Responses;

public sealed record WatchlistItem(MediaType Type, int Id, string Title, string? ReleaseDate, string? PosterPath);
