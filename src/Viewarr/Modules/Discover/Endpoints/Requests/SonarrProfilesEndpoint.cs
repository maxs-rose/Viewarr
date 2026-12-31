using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Requests;

public sealed class SonarrProfilesEndpoint(SonarrService service) : Endpoint<SonarProfilesRequest, Results<Ok<List<QualityProfile>>, NotFound>>
{
    public override void Configure()
    {
        Get("/requests/sonarr/profiles");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Ok<List<QualityProfile>>, NotFound>> ExecuteAsync(SonarProfilesRequest req, CancellationToken ct)
    {
        var result = await service.GetProfiles(req.Server, ct);

        return result is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(result.ConvertAll(x => new QualityProfile(x.Id, x.Name)));
    }
}