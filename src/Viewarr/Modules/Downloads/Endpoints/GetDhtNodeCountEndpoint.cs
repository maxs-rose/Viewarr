using Aria2;
using FastEndpoints;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class GetDhtNodeCountEndpoint(Aria2Lib aria2) : EndpointWithoutRequest<DhtNodeCount>
{
    public override void Configure()
    {
        Get("/dht/count");
        Group<DownloadGroup>();
    }

    public override Task<DhtNodeCount> ExecuteAsync(CancellationToken ct)
    {
        return aria2.GetDhtNodeCountAsync();
    }
}