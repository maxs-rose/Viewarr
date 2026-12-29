using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Responses;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper]
internal static partial class MediaDetailsMapper
{
    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    [MapProperty(nameof(TvDetails.Name), nameof(MediaDetailsTv.Title))]
    [MapProperty(nameof(TvDetails.OriginalName), nameof(MediaDetailsTv.OriginalTitle))]
    [MapProperty(nameof(TvDetails.FirstAirDate), nameof(MediaDetailsTv.ReleaseDate))]
    public static partial MediaDetailsTv ToResponse(this TvDetails source);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    public static partial MediaDetailsMovie ToResponse(this MovieDetails source);

    public static partial List<EpisodeResponse> ToResponses(this List<TvEpisode> source);
}
