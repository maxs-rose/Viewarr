using FastEndpoints;

namespace Viewarr.Modules.Downloads.Contracts.Requests;

public sealed record RemoveDownloadRequest([property: RouteParam] Guid DownloadId)
{
    [QueryParam]
    public bool? RemoveFiles { get; set; } = false;
}