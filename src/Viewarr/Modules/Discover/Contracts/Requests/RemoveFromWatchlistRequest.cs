using FastEndpoints;
using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Endpoints.Watchlist;

public sealed record RemoveFromWatchlistRequest([property: RouteParam] MediaType Type, [property: RouteParam] int Id)
{
    [QueryParam]
    public int? Season { get; set; }
}