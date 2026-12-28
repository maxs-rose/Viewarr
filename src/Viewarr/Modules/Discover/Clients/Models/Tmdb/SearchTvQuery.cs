using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record SearchTvQuery : PaginatedQuery
{
    [AliasAs("query")]
    public string? Query { get; init; }

    [AliasAs("first_air_date_year")]
    public int? FirstAirDateYear { get; init; }
}
