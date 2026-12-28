using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName)]
internal static partial class TvMapper
{
    public static partial TvResponse ToResponse(this DiscoveryTv source);

    public static partial List<TvResponse> ToResponses(this List<DiscoveryTv> source);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    [MapProperty(nameof(DiscoverTvRequest.From), nameof(DiscoveryTvQuery.FirstAirDateFrom))]
    [MapProperty(nameof(DiscoverTvRequest.To), nameof(DiscoveryTvQuery.FirstAirDateTo))]
    [MapProperty(nameof(DiscoverTvRequest.Language), nameof(DiscoveryTvQuery.WithOriginalLanguage))]
    [MapProperty(nameof(DiscoverTvRequest.ScoreMin), nameof(DiscoveryTvQuery.VoteAverageMin))]
    [MapProperty(nameof(DiscoverTvRequest.ScoreMax), nameof(DiscoveryTvQuery.VoteAverageMax))]
    [MapProperty(nameof(DiscoverTvRequest.VotesMin), nameof(DiscoveryTvQuery.VoteCountMin))]
    [MapProperty(nameof(DiscoverTvRequest.VotesMax), nameof(DiscoveryTvQuery.VoteCountMax))]
    [MapProperty(nameof(DiscoverTvRequest.Sort), nameof(DiscoveryTvQuery.SortBy))]
    [MapperIgnoreTarget(nameof(DiscoveryTvQuery.Language))]
    public static partial DiscoveryTvQuery ToQuery(
        this DiscoverTvRequest source,
        string? withGenres,
        string? withStatus,
        string? withKeywords,
        string? withoutKeywords,
        string? withWatchProviders,
        string? watchRegion);

    [MapperRequiredMapping(RequiredMappingStrategy.None)]
    public static partial SearchTvQuery ToSearchQuery(this DiscoverTvRequest source, int? firstAirDateYear);

    private static string? ToLanguageCode(TvLanguage? language)
    {
        return language?.ToString().ToLowerInvariant();
    }
}
