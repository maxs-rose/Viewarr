using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper]
internal static partial class MediaDetailsMapper
{
    public static MediaDetailsTv ToResponse(this TvDetails source, Watchlist? watchlist, List<MediaRequest> requests)
    {
        // As with the watchlist, no seasons means the whole show. A show can be requested on several servers
        var allRequested = requests.Any(x => x.Seasons.Count == 0);

        var seasons = source.Seasons.ConvertAll(x => ToSeason(
            x,
            watchlist is { Seasons.Count: 0 } || (watchlist?.Seasons.Contains(x.SeasonNumber) ?? false),
            allRequested || requests.Any(r => r.Seasons.Contains(x.SeasonNumber))));

        return ToTv(
            source,
            watchlist is { Seasons.Count: 0 } || seasons.All(x => x.InWatchlist),
            allRequested || (requests.Count > 0 && seasons.All(x => x.Requested)),
            seasons);
    }

    public static MediaDetailsMovie ToResponse(this MovieDetails source, Watchlist? watchlist, List<MediaRequest> requests)
    {
        return ToMovie(source, watchlist is not null, requests.Count > 0);
    }

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    [MapProperty(nameof(TvDetails.Name), nameof(MediaDetailsTv.Title))]
    [MapProperty(nameof(TvDetails.OriginalName), nameof(MediaDetailsTv.OriginalTitle))]
    [MapProperty(nameof(TvDetails.FirstAirDate), nameof(MediaDetailsTv.ReleaseDate))]
    private static partial MediaDetailsTv ToTv(TvDetails source, bool inWatchlist, bool requested, List<SeasonResponse> seasons);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    private static partial MediaDetailsMovie ToMovie(MovieDetails source, bool inWatchlist, bool requested);

    private static partial SeasonResponse ToSeason(TvSeason source, bool inWatchlist, bool requested);

    public static partial List<EpisodeResponse> ToResponses(this List<TvEpisode> source);
}