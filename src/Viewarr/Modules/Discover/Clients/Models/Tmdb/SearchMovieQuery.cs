using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public sealed record SearchMovieQuery : PaginatedQuery
{
    [AliasAs("query")]
    public string? Query { get; init; }

    [AliasAs("primary_release_year")]
    public int? PrimaryReleaseYear { get; init; }
}
