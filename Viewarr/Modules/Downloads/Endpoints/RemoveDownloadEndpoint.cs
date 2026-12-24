using FastEndpoints;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class RemoveDownloadEndpoint(DownloadManager manager) : EndpointWithoutRequest<string>
{
    public override void Configure()
    {
        Delete("{downloadId:guid}");
        Group<DownloadGroup>();
    }

    public override async Task<string> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<Guid>("downloadId");
        await manager.RemoveDownloadResult(id, ct);

        return "Deleted";
    }
}