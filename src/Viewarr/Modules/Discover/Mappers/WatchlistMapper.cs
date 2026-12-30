using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper]
internal static partial class WatchlistMapper
{
    public static partial IQueryable<WatchlistItem> ToResponse(this IQueryable<Watchlist> watchlist);

    [MapProperty(nameof(Watchlist.TmdbId), nameof(WatchlistItem.Id))]
    [MapperIgnoreSource(nameof(Watchlist.Seasons))]
    [MapperIgnoreSource(nameof(Watchlist.AddedDate))]
    private static partial WatchlistItem ToResponse(this Watchlist watchlist);
}