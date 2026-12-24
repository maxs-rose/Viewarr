using FastEndpoints;
using Viewarr.Modules.Downloads.Jobs;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class GetDownloadsEndpoint(IDownloadManager manager) : EndpointWithoutRequest<Dictionary<Guid, DownloadResult>>
{
    public override void Configure()
    {
        Get(string.Empty);
        Group<DownloadGroup>();
    }

    public override async Task<Dictionary<Guid, DownloadResult>> ExecuteAsync(CancellationToken ct)
    {
        return await manager.Downloads(ct);
    }
}