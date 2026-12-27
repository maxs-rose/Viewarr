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
    private static DateTime NeverExpires => DateTime.UtcNow.AddYears(100);

    public async Task<Guid> AddUri(string uri, string dir, CancellationToken ct)
    {
        if (uri.StartsWith("magnet:"))
            return await new DownloadCommand(DownloadType.Magnet, uri, dir).QueueJobAsync(expireOn: NeverExpires, ct: ct);
        if (uri.StartsWith("http://") || uri.StartsWith("https://"))
            return await new DownloadCommand(DownloadType.Direct, uri, dir).QueueJobAsync(expireOn: NeverExpires, ct: ct);

        throw new ArgumentException("Invalid uri must start with one of 'magnet:', 'http://', or 'https://'", nameof(uri));
    }

    public async Task<Guid> AddTorrent(byte[] torrent, string dir, CancellationToken ct)
    {
        return await new DownloadCommand(DownloadType.Torrent, string.Empty, dir)
        {
            Torrent = torrent
        }.QueueJobAsync(expireOn: NeverExpires, ct: ct);
    }

    public async Task<bool> CancelDownload(Guid id, CancellationToken ct)
    {
        await downloadTracker.CancelJobAsync(id, ct);

        return true;
    }

    public async Task<bool> RemoveDownloadResult(Guid id, bool removeFiles, CancellationToken ct)
    {
        var download = await downloadManager.Download(id, ct);

        if (await downloadManager.RemoveDownload(id, ct) is not { } downloadId)
            return false;

        try
        {
            if (!removeFiles)
                aria2.RemoveDownloadResult(downloadId);
            else if (!await aria2.DeleteDownloadAsync(downloadId) && download is not null)
                DownloadFiles.Delete(download.Dir, [..download.Files.Select(f => f.Path)]);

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