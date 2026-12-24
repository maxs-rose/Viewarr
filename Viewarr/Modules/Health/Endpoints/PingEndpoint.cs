using FastEndpoints;
using Viewarr.Modules.Health.Contracts.Responses;

namespace Viewarr.Modules.Health.Endpoints;

public sealed class PingEndpoint : EndpointWithoutRequest<PingResponse>
{
    public override void Configure()
    {
        Get("ping");
        AllowAnonymous();
    }

    public override async Task<PingResponse> ExecuteAsync(CancellationToken ct)
    {
        return new PingResponse("pong");
    }
}