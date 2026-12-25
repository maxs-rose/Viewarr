using Viewarr.Modules.Downloads.Jobs;

namespace Viewarr.Modules.Downloads.Services;

public interface IDownloadManager
{
    Task<bool> DownloadExists(Guid id, CancellationToken ct);
    Task<Guid?> RemoveDownload(Guid id, CancellationToken ct);
    Task<DownloadResult?> Download(Guid id, CancellationToken ct);
    Task<Dictionary<Guid, DownloadResult>> Downloads(CancellationToken ct);
}