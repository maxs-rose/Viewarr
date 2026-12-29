using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper]
public static partial class WatchlistMapper
{
    public static partial IQueryable<WatchlistItem> ToResponse(this IQueryable<Watchlist> watchlist);

    [MapperIgnoreSource(nameof(Watchlist.Seasons))]
    [MapProperty(nameof(Watchlist.TmdbId), nameof(WatchlistItem.Id))]
    private static partial WatchlistItem ToResponse(this Watchlist watchlist);
}