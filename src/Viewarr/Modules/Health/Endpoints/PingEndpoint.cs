using FastEndpoints;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Health.Contracts.Responses;

namespace Viewarr.Modules.Health.Endpoints;

public sealed class PingEndpoin(ITmdbClient client) : EndpointWithoutRequest<PingResponse>
{
    public override void Configure()
    {
        Get("ping");
        AllowAnonymous();
    }

    public override async Task<PingResponse> ExecuteAsync(CancellationToken ct)
    {
        var res = await client.Authenticate(ct);

        Logger.LogInformation("Res: {Res} {@Content}", res.StatusCode, res.Content);

        return new PingResponse("pong");
    }
}