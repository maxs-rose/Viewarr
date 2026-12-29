using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Persistance.Models;

public sealed class Watchlist
{
    public int TmdbId { get; set; }
    public MediaType Type { get; set; }

    public ICollection<int> Seasons { get; set; } = [];

    public DateTime AddedDate { get; set; }
}