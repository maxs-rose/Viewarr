using Aria2;
using Destructurama.Attributed;
using FastEndpoints;
using Viewarr.Jobs;

namespace Viewarr.Modules.Downloads.Jobs;

public sealed record DownloadCommand(DownloadType DownloadType, string Link, string OutputDir) : TracedJob, ITrackableJob<JobResult<DownloadResult>>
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

public sealed record DownloadResult
{
    public DownloadJobStatus Status { get; set; }

    public string? TorrentName { get; set; }
    public string? InfoHash { get; set; }
    public long TotalLength { get; set; } = 1;
    public long CompletedLength { get; set; }
    public long DownloadSpeed { get; set; }
    public List<string> Files { get; set; } = [];
}

public enum DownloadType
{
    Direct,
    Magnet,
    Torrent
}

public sealed class DownloadJob(ILogger<DownloadJob> logger, IJobTracker<DownloadCommand> tracker, Aria2Lib aria2) : ICommandHandler<DownloadCommand, JobResult<DownloadResult>>
{
    private static readonly TimeSpan ProgressInterval = TimeSpan.FromSeconds(1);

    public async Task<JobResult<DownloadResult>> ExecuteAsync(DownloadCommand command, CancellationToken ct)
    {
        var download = new DownloadResult { Status = DownloadJobStatus.Pending };
        var result = new JobResult<DownloadResult>(3)
        {
            CurrentStep = 1,
            CurrentStatus = "Pending",
            Result = download
        };

        await using var cancel = ct.Register(() =>
        {
            logger.LogInformation("Direct download job cancelled");
            download.Status = DownloadJobStatus.Cancelled;
            result.CurrentStep = 3;
            result.CurrentStatus = "Cancelled";
            aria2.CancelDownload(command.TrackingID);

            tracker.StoreJobResultAsync(command.TrackingID, result, CancellationToken.None).GetAwaiter().GetResult();
        });

        await tracker.StoreJobResultAsync(command.TrackingID, result, ct);

        try
        {
            result.CurrentStep = 2;
            result.CurrentStatus = "Downloading";
            download.Status = DownloadJobStatus.Downloading;
            await tracker.StoreJobResultAsync(command.TrackingID, result, ct);

            var downloadTask = StartDownload(command, ct);

            // The delay ignores ct because cancelling already ends downloadTask, and with it the loop.
            while (await Task.WhenAny(downloadTask, Task.Delay(ProgressInterval, CancellationToken.None)) != downloadTask)
            {
                await UpdateProgress(command.TrackingID, download);
                await tracker.StoreJobResultAsync(command.TrackingID, result, ct);
            }

            var downloadStatus = await downloadTask;
            await UpdateProgress(command.TrackingID, download);

            download.Status = downloadStatus == DownloadStatus.Complete ? DownloadJobStatus.Finished : DownloadJobStatus.Failed;
            result.CurrentStep = 3;
            result.CurrentStatus = download.Status.ToString();

            return result;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            download.Status = DownloadJobStatus.Failed;
            result.CurrentStep = 3;
            result.CurrentStatus = "Failed";
            await tracker.StoreJobResultAsync(command.TrackingID, result, ct);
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

    private async Task UpdateProgress(Guid id, DownloadResult result)
    {
        var status = await aria2.TellStatusAsync(id);

        if (status is null) return;

        result.TorrentName ??= status.Torrent?.Name;
        result.InfoHash ??= status.Torrent?.InfoHash;
        result.CompletedLength = status.CompletedLength;
        result.TotalLength = status.TotalLength;
        result.DownloadSpeed = status.DownloadSpeed;

        if (result.TotalLength <= 0)
        {
            result.TotalLength = 1;
            result.CompletedLength = 0;
        }

        result.Files = status.Files
            .Where(x => x.Selected)
            .Select(x => x.Path)
            .ToList();

        logger.LogTrace("Download: {@Status}", result);
    }
}