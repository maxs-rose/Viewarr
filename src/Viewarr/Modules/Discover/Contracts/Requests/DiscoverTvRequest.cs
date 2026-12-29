using FastEndpoints;

namespace Viewarr.Modules.Discover.Contracts.Requests;

public sealed record DiscoverTvRequest : DiscoverRequest
{
    [QueryParam] [BindFrom("status")]
    public TvStatus[]? Status { get; init; }

    [QueryParam] [BindFrom("ratings")]
    public TvRating[]? Ratings { get; init; }
}