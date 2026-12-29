using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName)]
[UseStaticMapper(typeof(LanguageMapper))]
internal static partial class MovieMapper
{
    public static partial MovieResponse ToResponse(this DiscoveryMovie source);

    public static partial List<MovieResponse> ToResponses(this List<DiscoveryMovie> source);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    [MapProperty(nameof(DiscoverMovieRequest.From), nameof(DiscoveryMovieQuery.ReleaseDateFrom))]
    [MapProperty(nameof(DiscoverMovieRequest.To), nameof(DiscoveryMovieQuery.ReleaseDateTo))]
    [MapProperty(nameof(DiscoverMovieRequest.Language), nameof(DiscoveryMovieQuery.WithOriginalLanguage))]
    [MapProperty(nameof(DiscoverMovieRequest.ScoreMin), nameof(DiscoveryMovieQuery.VoteAverageMin))]
    [MapProperty(nameof(DiscoverMovieRequest.ScoreMax), nameof(DiscoveryMovieQuery.VoteAverageMax))]
    [MapProperty(nameof(DiscoverMovieRequest.VotesMin), nameof(DiscoveryMovieQuery.VoteCountMin))]
    [MapProperty(nameof(DiscoverMovieRequest.VotesMax), nameof(DiscoveryMovieQuery.VoteCountMax))]
    [MapProperty(nameof(DiscoverMovieRequest.Sort), nameof(DiscoveryMovieQuery.SortBy))]
    public static partial DiscoveryMovieQuery ToQuery(
        this DiscoverMovieRequest source,
        string? withGenres,
        string? withKeywords,
        string? withoutKeywords,
        string? withWatchProviders,
        string? watchRegion);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    public static partial SearchMovieQuery ToSearchQuery(this DiscoverMovieRequest source, int? primaryReleaseYear);
}
