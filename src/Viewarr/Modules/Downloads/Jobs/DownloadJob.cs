using Aria2;
using Destructurama.Attributed;
using FastEndpoints;
using Viewarr.Jobs;
using Viewarr.Modules.Downloads.Contracts.Events;

namespace Viewarr.Modules.Downloads.Jobs;

public sealed record DownloadCommand(DownloadType DownloadType, string Link, string OutputDir) : TracedJob, ITrackableJob<DownloadResult>
{
    /// <summary>The raw .torrent file, for <see cref="DownloadType.Torrent" />.</summary>
    [NotLogged]
    public byte[]? Torrent { get; init; }

    public Guid TrackingID { get; set; }
}

public enum DownloadJobStatus
{
    Pending,
    Downloading,
    Finished,
    Failed,
    Cancelled
}

public sealed record DownloadFileProgress(string Path, long Length, long CompletedLength);

public sealed record DownloadResult : IJobResult
{
    public DownloadJobStatus Status { get; set; }

    public string? TorrentName { get; set; }
    public string? InfoHash { get; set; }
    public long TotalLength { get; set; } = 1;
    public long CompletedLength { get; set; }
    public long DownloadSpeed { get; set; }
    public List<DownloadFileProgress> Files { get; set; } = [];
    public int Connections { get; set; }
    public int Seeders { get; set; }
    public string Dir { get; set; } = string.Empty;

    public bool IsComplete => Status is DownloadJobStatus.Failed or DownloadJobStatus.Finished or DownloadJobStatus.Cancelled;
}

public enum DownloadType
{
    Direct,
    Magnet,
    Torrent
}

public sealed class DownloadJob(
    ILogger<DownloadJob> logger,
    IJobTracker<DownloadCommand> tracker,
    Aria2Lib aria2,
    IHostApplicationLifetime lifetime
) : ICommandHandler<DownloadCommand, DownloadResult>
{
    private static readonly TimeSpan ProgressInterval = TimeSpan.FromSeconds(1);
    private DownloadResult? _lastPublished;

    public async Task<DownloadResult> ExecuteAsync(DownloadCommand command, CancellationToken ct)
    {
        var download = new DownloadResult
        {
            Status = DownloadJobStatus.Pending,
            Dir = command.OutputDir
        };
        await StoreJobResultAsync(command.TrackingID, download, ct);

        await using var cancel = ct.Register(() =>
        {
            logger.LogInformation("Download job cancelled");
            download.Status = lifetime.ApplicationStopping.IsCancellationRequested ? DownloadJobStatus.Pending : DownloadJobStatus.Cancelled;
            aria2.CancelDownload(command.TrackingID);

            StoreJobResultAsync(command.TrackingID, download, CancellationToken.None).GetAwaiter().GetResult();
        });

        try
        {
            download.Status = DownloadJobStatus.Downloading;
            await StoreJobResultAsync(command.TrackingID, download, ct);

            var downloadTask = StartDownload(command, ct);

            // The delay ignores ct because cancelling already ends downloadTask, and with it the loop.
            while (await Task.WhenAny(downloadTask, Task.Delay(ProgressInterval, CancellationToken.None)) != downloadTask)
            {
                await UpdateProgress(command.TrackingID, download, ct);
                await StoreJobResultAsync(command.TrackingID, download, ct);
            }

            var downloadStatus = await downloadTask;
            download.Status = downloadStatus == DownloadStatus.Complete ? DownloadJobStatus.Finished : DownloadJobStatus.Failed;
            await UpdateProgress(command.TrackingID, download, ct);

            await StoreJobResultAsync(command.TrackingID, download, ct);

            return download;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            download.Status = DownloadJobStatus.Failed;
            await StoreJobResultAsync(command.TrackingID, download, ct);
            throw;
        }
    }

    private Task<DownloadStatus> StartDownload(DownloadCommand command, CancellationToken ct)
    {
        return command.DownloadType switch
        {
            DownloadType.Direct => aria2.DownloadAsync(command.Link, command.OutputDir, command.TrackingID, cancellationToken: ct),
            DownloadType.Magnet => aria2.AddMagnetAsync(command.Link, command.OutputDir, command.TrackingID, [], cancellationToken: ct),
            DownloadType.Torrent => aria2.AddTorrentAsync(
                command.Torrent ?? throw new InvalidOperationException("The torrent download has no torrent file"),
                command.OutputDir,
                command.TrackingID,
                cancellationToken: ct),
            _ => throw new ArgumentOutOfRangeException(nameof(command), command.DownloadType, "Unknown download type")
        };
    }

    private async Task UpdateProgress(Guid id, DownloadResult result, CancellationToken ct)
    {
        var status = await aria2.TellStatusAsync(id);

        if (status is null) return;

        result.TorrentName ??= status.Torrent?.Name;
        result.InfoHash ??= status.Torrent?.InfoHash;
        result.CompletedLength = status.CompletedLength;
        result.TotalLength = status.TotalLength;
        result.DownloadSpeed = status.DownloadSpeed;
        result.Connections = status.Connections;
        result.Seeders = status.Seeders;

        if (result.TotalLength <= 0)
        {
            result.TotalLength = 1;
            result.CompletedLength = 0;
        }

        result.Files = status.Files
            .Where(x => x.Selected)
            .Select(x => new DownloadFileProgress(x.Path, x.Length, x.CompletedLength))
            .ToList();

        logger.LogTrace("Download: {@Status}", result);
    }

    private async Task StoreJobResultAsync(Guid id, DownloadResult result, CancellationToken ct)
    {
        var unchanged = _lastPublished is not null
                        && _lastPublished.Files.SequenceEqual(result.Files)
                        && _lastPublished == result with { Files = _lastPublished.Files };

        if (unchanged) return;
        _lastPublished = result with { };

        await tracker.StoreJobResultAsync(id, result, ct);
        await new DownloadUpdate(id).PublishAsync(Mode.WaitForNone, ct);
    }
}