using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using Viewarr.Modules.Downloads.Contracts.Responses;
using Viewarr.Modules.Downloads.Jobs;
using Viewarr.Modules.Downloads.Options;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class GetDownloadProgressEndpoint(IDownloadManager manager, IJobTracker<DownloadCommand> jobTracker, IOptions<DownloadConfig> options)
    : EndpointWithoutRequest<Results<Ok<DownloadResponse>, NotFound>>
{
    private readonly DownloadConfig _config = options.Value;

    public override void Configure()
    {
        Get("{downloadId:guid}");
        Group<DownloadGroup>();
    }

    public override async Task<Results<Ok<DownloadResponse>, NotFound>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<Guid>("downloadId");

        if (!await manager.DownloadExists(id, ct)) return TypedResults.NotFound();

        var result = await jobTracker.GetJobResultAsync<DownloadResult>(id, ct);

        Logger.LogDebug("Tracking: {@Result}", result);

        if (result is null)
            return TypedResults.Ok(new DownloadResponse
            {
                Status = DownloadJobStatus.Pending,
                TotalLength = 0,
                CompletedLength = 0,
                DownloadSpeed = 0,
                Connections = 0,
                Seeders = 0,
                Files = [],
                Dir = _config.DefaultPath,
                IsMetadataDownload = true
            });

        return TypedResults.Ok(new DownloadResponse
        {
            Name = result.TorrentName,
            Status = result.Status,
            TotalLength = result.TotalLength,
            CompletedLength = result.CompletedLength,
            DownloadSpeed = result.DownloadSpeed,
            Connections = result.Connections,
            Seeders = result.Seeders,
            Files = result.Files,
            Dir = result.Dir,
            IsMetadataDownload = result.Files.Count == 0 || result.Files.Any(f => f.Path.StartsWith("[METADATA]"))
        });
    }
}