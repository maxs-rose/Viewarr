using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Contracts.Requests;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Mappers;
using Viewarr.Modules.Discover.Persistance.Models;
using Viewarr.Modules.Discover.Services;
using SonarrService = Viewarr.Modules.Discover.Persistance.Models.SonarrService;

namespace Viewarr.Modules.Discover.Endpoints.Services;

public sealed class UpdateServiceEndpoint(IDiscoverDbContext dbContext, ISonarrClient sonarrClient) : Endpoint<UpdateServiceRequest, Results<Ok<ServiceConfigurationResponse>, Conflict, BadRequest>>
{
    public override void Configure()
    {
        Post("/services");
        Group<DiscoveryGroup>();
        RequestBinder(new Binder());
    }

    public override Task<Results<Ok<ServiceConfigurationResponse>, Conflict, BadRequest>> ExecuteAsync(UpdateServiceRequest req, CancellationToken ct)
    {
        return req switch
        {
            UpdateSonarrServiceRequest sonarr => Sonarr(sonarr, ct),
            UpdateJellyfinServiceRequest jellyfin => Jellyfin(jellyfin, ct)
        };
    }

    private async Task<Results<Ok<ServiceConfigurationResponse>, Conflict, BadRequest>> Sonarr(UpdateSonarrServiceRequest update, CancellationToken ct)
    {
        if (await dbContext.Services.OfType<SonarrService>().AnyAsync(x => x.Name == update.Name, ct))
            return TypedResults.Conflict();

        var service = new SonarrService
        {
            Name = update.Name,
            Hostname = update.Hostname,
            ApiKey = update.ApiKey
        };

        var info = await sonarrClient.GetApiInfo(service, ct);

        if (!info.IsSuccessful) return TypedResults.BadRequest();

        service.Version = info.Content?.Current ?? "v3";

        dbContext.Services.Add(service);

        await dbContext.SaveChangesAsync(ct);

        return TypedResults.Ok(service.ToResponse());
    }

    private async Task<Results<Ok<ServiceConfigurationResponse>, Conflict, BadRequest>> Jellyfin(UpdateJellyfinServiceRequest update, CancellationToken ct)
    {
        if (await dbContext.Services.OfType<JellyfinService>().AnyAsync(x => x.Name == update.Name, ct))
            return TypedResults.Conflict();

        var service = new JellyfinService
        {
            Name = update.Name,
            Hostname = update.Hostname,
            ApiKey = update.ApiKey
        };

        dbContext.Services.Add(service);

        await dbContext.SaveChangesAsync(ct);

        return TypedResults.Ok(service.ToResponse());
    }

    private sealed class Binder : IRequestBinder<UpdateServiceRequest>
    {
        public async ValueTask<UpdateServiceRequest> BindAsync(BinderContext ctx, CancellationToken ct)
        {
            return await ctx.HttpContext.Request.ReadFromJsonAsync<UpdateServiceRequest>(ctx.SerializerOptions, ct) ?? throw new BadHttpRequestException("Request body is required");
        }
    }
}