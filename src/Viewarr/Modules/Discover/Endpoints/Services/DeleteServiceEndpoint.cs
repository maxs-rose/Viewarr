using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Services;

public sealed class DeleteServiceEndpoint(IDiscoverDbContext dbContext)
    : Endpoint<DeleteServiceRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Delete("/services/{Id}");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(DeleteServiceRequest req, CancellationToken ct)
    {
        var service = await dbContext.Services.FindAsync([req.Id], ct);

        if (service is null)
            return TypedResults.NotFound();

        dbContext.Services.Remove(service);
        await dbContext.SaveChangesAsync(ct);

        return TypedResults.NoContent();
    }
}
