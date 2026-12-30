using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Services;

public sealed class ListServicesEndpoint(IDiscoverDbContext dbContext)
    : EndpointWithoutRequest<List<ServiceConfigurationResponse>>
{
    public override void Configure()
    {
        Get("/services");
        Group<DiscoveryGroup>();
    }

    public override async Task<List<ServiceConfigurationResponse>> ExecuteAsync(CancellationToken ct)
    {
        var services = await dbContext.Services
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

        return services.ConvertAll(x => x.ToResponse());
    }
}
