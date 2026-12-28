using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record DiscoveryTvQuery : PaginatedQuery
{
    [AliasAs("language")]
    public string? Language { get; init; }

    [AliasAs("sort_by")]
    public TmdbTvSort? SortBy { get; init; }

    [AliasAs("timezone")]
    public string? Timezone { get; init; }

    [AliasAs("include_adult")]
    public bool? IncludeAdult { get; init; }

    [AliasAs("include_null_first_air_dates")]
    public bool? IncludeNullFirstAirDates { get; init; }

    [AliasAs("screened_theatrically")]
    public bool? ScreenedTheatrically { get; init; }

    [AliasAs("air_date.gte")]
    [Query(Format = "yyyy-MM-dd")]
    public DateOnly? AirDateFrom { get; init; }

    [AliasAs("air_date.lte")]
    [Query(Format = "yyyy-MM-dd")]
    public DateOnly? AirDateTo { get; init; }

    [AliasAs("first_air_date_year")]
    public int? FirstAirDateYear { get; init; }

    [AliasAs("first_air_date.gte")]
    [Query(Format = "yyyy-MM-dd")]
    public DateOnly? FirstAirDateFrom { get; init; }

    [AliasAs("first_air_date.lte")]
    [Query(Format = "yyyy-MM-dd")]
    public DateOnly? FirstAirDateTo { get; init; }

    [AliasAs("vote_average.gte")]
    public double? VoteAverageMin { get; init; }

    [AliasAs("vote_average.lte")]
    public double? VoteAverageMax { get; init; }

    [AliasAs("vote_count.gte")]
    public int? VoteCountMin { get; init; }

    [AliasAs("vote_count.lte")]
    public int? VoteCountMax { get; init; }

    [AliasAs("with_runtime.gte")]
    public int? RuntimeMin { get; init; }

    [AliasAs("with_runtime.lte")]
    public int? RuntimeMax { get; init; }

    [AliasAs("watch_region")]
    public string? WatchRegion { get; init; }

    [AliasAs("with_watch_monetization_types")]
    public string? WithWatchMonetizationTypes { get; init; }

    [AliasAs("with_watch_providers")]
    public string? WithWatchProviders { get; init; }

    [AliasAs("without_watch_providers")]
    public string? WithoutWatchProviders { get; init; }

    [AliasAs("with_companies")]
    public string? WithCompanies { get; init; }

    [AliasAs("without_companies")]
    public string? WithoutCompanies { get; init; }

    [AliasAs("with_genres")]
    public string? WithGenres { get; init; }

    [AliasAs("without_genres")]
    public string? WithoutGenres { get; init; }

    [AliasAs("with_keywords")]
    public string? WithKeywords { get; init; }

    [AliasAs("without_keywords")]
    public string? WithoutKeywords { get; init; }

    [AliasAs("with_networks")]
    public int? WithNetworks { get; init; }

    [AliasAs("with_origin_country")]
    public string? WithOriginCountry { get; init; }

    [AliasAs("with_original_language")]
    public string? WithOriginalLanguage { get; init; }

    [AliasAs("with_status")]
    public string? WithStatus { get; init; }

    [AliasAs("with_type")]
    public string? WithType { get; init; }
}