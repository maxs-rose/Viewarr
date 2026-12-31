using FastEndpoints;
using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Contracts.Requests;

public sealed record RemoveMediaRequest([property: RouteParam] MediaType Type, [property: RouteParam] int TmdbId)
{
    [QueryParam]
    public string Service { get; init; } = string.Empty;

    [QueryParam]
    public int? Season { get; init; }
}
