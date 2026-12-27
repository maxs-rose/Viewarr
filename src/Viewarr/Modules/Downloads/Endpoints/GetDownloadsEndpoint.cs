using FastEndpoints;
using Viewarr.Modules.Downloads.Contracts.Responses;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class GetDownloadsEndpoint(IDownloadManager manager) : EndpointWithoutRequest<Dictionary<Guid, DownloadResponse>>
{
    public override void Configure()
    {
        Get(string.Empty);
        Group<DownloadGroup>();
    }

    public override async Task<Dictionary<Guid, DownloadResponse>> ExecuteAsync(CancellationToken ct)
    {
        return (await manager.Downloads(ct))
            .ToDictionary(x => x.Key, x => new DownloadResponse
            {
                Status = x.Value.Status,
                Name = x.Value.TorrentName,
                TotalLength = x.Value.TotalLength,
                CompletedLength = x.Value.CompletedLength,
                DownloadSpeed = x.Value.DownloadSpeed,
                Connections = x.Value.Connections,
                Seeders = x.Value.Seeders,
                Files = x.Value.Files,
                Dir = x.Value.Dir,
                IsMetadataDownload = x.Value.Files.Count == 0 || x.Value.Files.Any(f => f.Path.StartsWith("[METADATA]"))
            });
    }
}