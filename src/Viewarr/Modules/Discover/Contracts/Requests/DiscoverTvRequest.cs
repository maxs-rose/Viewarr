using System.ComponentModel;
using FastEndpoints;
using FluentValidation;
using Viewarr.Contracts.Request;

namespace Viewarr.Modules.Discover.Contracts.Requests;

public sealed record DiscoverTvRequest : PaginatedRequest
{
    [QueryParam] [BindFrom("query")]
    public string? Query { get; init; }

    [QueryParam] [BindFrom("sort")] [DefaultValue(DiscoverSort.Popularity)]
    public DiscoverSort Sort { get; init; } = DiscoverSort.Popularity;

    [QueryParam] [BindFrom("from")]
    public DateOnly? From { get; init; }

    [QueryParam] [BindFrom("to")]
    public DateOnly? To { get; init; }

    [QueryParam] [BindFrom("genres")]
    public int[]? Genres { get; init; }

    [QueryParam] [BindFrom("status")]
    public TvStatus[]? Status { get; init; }

    [QueryParam] [BindFrom("keywords")]
    public string[]? Keywords { get; init; }

    [QueryParam] [BindFrom("excludeKeywords")]
    public string[]? ExcludeKeywords { get; init; }

    [QueryParam] [BindFrom("language")] [DefaultValue(TvLanguage.En)]
    public TvLanguage? Language { get; init; } = TvLanguage.En;

    [QueryParam] [BindFrom("ratings")]
    public TvRating[]? Ratings { get; init; }

    [QueryParam] [BindFrom("runtimeMin")]
    public int? RuntimeMin { get; init; }

    [QueryParam] [BindFrom("runtimeMax")]
    public int? RuntimeMax { get; init; }

    [QueryParam] [BindFrom("scoreMin")]
    public double? ScoreMin { get; init; }

    [QueryParam] [BindFrom("scoreMax")]
    public double? ScoreMax { get; init; }

    [QueryParam] [BindFrom("votesMin")]
    public int? VotesMin { get; init; }

    [QueryParam] [BindFrom("votesMax")]
    public int? VotesMax { get; init; }

    [QueryParam] [BindFrom("region")] [DefaultValue(WatchRegion.US)]
    public WatchRegion Region { get; init; } = WatchRegion.US;

    [QueryParam] [BindFrom("providers")]
    public int[]? Providers { get; init; }

    public sealed class Validator : Validator<DiscoverTvRequest>
    {
        public Validator()
        {
            RuleFor(x => x.Sort).IsInEnum();
            RuleFor(x => x.Region).IsInEnum();
            RuleFor(x => x.Language).IsInEnum();
            RuleForEach(x => x.Status).IsInEnum();
            RuleForEach(x => x.Ratings).IsInEnum();
        }
    }
}