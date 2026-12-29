using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Contracts.Requests;

public sealed record AddToWatchlistRequest(MediaType Type, int Id, int? Season);