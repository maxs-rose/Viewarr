using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper]
internal static partial class MediaDetailsMapper
{
    public static MediaDetailsTv ToResponse(this TvDetails source, Watchlist? watchlist)
    {
        var seasons = source.Seasons.ConvertAll(x => ToSeason(x, watchlist is { Seasons.Count: 0 } || (watchlist?.Seasons.Contains(x.SeasonNumber) ?? false)));

        return ToTv(source, watchlist is { Seasons.Count: 0 } || seasons.All(x => x.InWatchlist), seasons);
    }

    public static MediaDetailsMovie ToResponse(this MovieDetails source, Watchlist? watchlist)
    {
        return ToMovie(source, watchlist is not null);
    }

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    [MapProperty(nameof(TvDetails.Name), nameof(MediaDetailsTv.Title))]
    [MapProperty(nameof(TvDetails.OriginalName), nameof(MediaDetailsTv.OriginalTitle))]
    [MapProperty(nameof(TvDetails.FirstAirDate), nameof(MediaDetailsTv.ReleaseDate))]
    private static partial MediaDetailsTv ToTv(TvDetails source, bool inWatchlist, List<SeasonResponse> seasons);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    private static partial MediaDetailsMovie ToMovie(MovieDetails source, bool inWatchlist);

    private static partial SeasonResponse ToSeason(TvSeason source, bool inWatchlist);

    public static partial List<EpisodeResponse> ToResponses(this List<TvEpisode> source);
}