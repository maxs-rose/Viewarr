using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public abstract record PaginatedQuery
{
    [AliasAs("page")]
    public int? Page { get; init; }
}
