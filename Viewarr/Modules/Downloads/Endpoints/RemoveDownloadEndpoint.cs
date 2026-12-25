using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed record RemoveDownloadRequest([property: RouteParam] Guid DownloadId)
{
    [QueryParam]
    public bool? RemoveFiles { get; set; } = false;
}

public sealed class RemoveDownloadEndpoint(DownloadManager manager) : Endpoint<RemoveDownloadRequest, Accepted>
{
    public override void Configure()
    {
        Delete("{downloadId:guid}");
        Group<DownloadGroup>();
    }

    public override async Task<Accepted> ExecuteAsync(RemoveDownloadRequest req, CancellationToken ct)
    {
        await manager.RemoveDownloadResult(req.DownloadId, req.RemoveFiles ?? false, ct);

        return TypedResults.Accepted((string?)null);
    }
}