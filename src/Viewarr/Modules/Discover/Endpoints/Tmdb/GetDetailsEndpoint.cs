using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Tmdb;

public sealed record DetailsRequest(
    [property: RouteParam] MediaType Type,
    [property: RouteParam] int Id);

public sealed class GetDetailsEndpoint(TmdbService service) : Endpoint<DetailsRequest, Results<Ok<MediaDetails>, NotFound>>
{
    public override void Configure()
    {
        Get("/tmdb/{Type}/{Id:int}");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Ok<MediaDetails>, NotFound>> ExecuteAsync(DetailsRequest req, CancellationToken ct)
    {
        return await service.GetDetails(req.Type, req.Id, ct) switch
        {
            null => TypedResults.NotFound(),
            var x => TypedResults.Ok(x)
        };
    }
}