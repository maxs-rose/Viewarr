using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Mappers;

internal static class WatchlistMapper
{
    public static WatchlistItem ToWatchlistItem(this DiscoveryMovie movie)
    {
        return new WatchlistItem(MediaType.Movie, movie.Id, movie.Title, movie.ReleaseDate, movie.PosterPath);
    }

    public static WatchlistItem ToWatchlistItem(this DiscoveryTv show)
    {
        return new WatchlistItem(MediaType.Tv, show.Id, show.Name, show.FirstAirDate, show.PosterPath);
    }
}
