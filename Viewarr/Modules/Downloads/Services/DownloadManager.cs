using Aria2;
using FastEndpoints;
using Viewarr.Modules.Downloads.Jobs;

namespace Viewarr.Modules.Downloads.Services;

public sealed class DownloadManager(
    ILogger<DownloadManager> logger,
    IJobTracker<DownloadCommand> downloadTracker,
    IDownloadManager downloadManager,
    Aria2Lib aria2)
{
    public async Task<Guid> AddUri(string uri, string? dir, CancellationToken ct)
    {
        return await new DownloadCommand(DownloadType.Magnet, uri, dir ?? Directory.CreateTempSubdirectory().Name).QueueJobAsync(ct: ct);
    }

    public async Task<Guid> AddTorrent(byte[] torrent, string? dir, CancellationToken ct)
    {
        return await new DownloadCommand(DownloadType.Torrent, string.Empty, dir ?? Directory.CreateTempSubdirectory().FullName)
        {
            Torrent = torrent
        }.QueueJobAsync(ct: ct);
    }

    public async Task<bool> CancelDownload(Guid id, CancellationToken ct)
    {
        await downloadTracker.CancelJobAsync(id, ct);

        return true;
    }

    public async Task<bool> RemoveDownloadResult(Guid id, CancellationToken ct)
    {
        if (await downloadManager.RemoveDownload(id, ct) is not { } downloadId)
            return false;

        try
        {
            aria2.RemoveDownloadResult(downloadId);

            return true;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to delete download");
            return false;
        }
    }

    public async Task<DownloadResult?> GetDownload(Guid id, CancellationToken ct)
    {
        return (await downloadManager.Downloads(ct)).GetValueOrDefault(id);
    }

    public async Task<Dictionary<Guid, DownloadResult>> ActiveDownloads(CancellationToken ct)
    {
        return (await downloadManager.Downloads(ct))
            .Where(x => x.Value.Status == DownloadJobStatus.Downloading)
            .ToDictionary(x => x.Key, x => x.Value);
    }

    public async Task<Dictionary<Guid, DownloadResult>> PendingDownloads(CancellationToken ct)
    {
        return (await downloadManager.Downloads(ct))
            .Where(x => x.Value.Status is DownloadJobStatus.Pending or DownloadJobStatus.Cancelled)
            .ToDictionary(x => x.Key, x => x.Value);
    }

    public async Task<Dictionary<Guid, DownloadResult>> FinishedDownloads(CancellationToken ct)
    {
        return (await downloadManager.Downloads(ct))
            .Where(x => x.Value.Status is DownloadJobStatus.Finished or DownloadJobStatus.Failed)
            .ToDictionary(x => x.Key, x => x.Value);
    }
}