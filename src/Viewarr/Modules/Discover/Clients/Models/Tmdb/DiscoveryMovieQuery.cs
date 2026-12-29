using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record DiscoveryMovieQuery : PaginatedQuery
{
    [AliasAs("sort_by")]
    public TmdbMovieSort? SortBy { get; init; }

    [AliasAs("primary_release_date.gte")]
    [Query(Format = "yyyy-MM-dd")]
    public DateOnly? ReleaseDateFrom { get; init; }

    [AliasAs("primary_release_date.lte")]
    [Query(Format = "yyyy-MM-dd")]
    public DateOnly? ReleaseDateTo { get; init; }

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

    [AliasAs("with_watch_providers")]
    public string? WithWatchProviders { get; init; }

    [AliasAs("with_genres")]
    public string? WithGenres { get; init; }

    [AliasAs("with_keywords")]
    public string? WithKeywords { get; init; }

    [AliasAs("without_keywords")]
    public string? WithoutKeywords { get; init; }

    [AliasAs("with_original_language")]
    public string? WithOriginalLanguage { get; init; }
}
