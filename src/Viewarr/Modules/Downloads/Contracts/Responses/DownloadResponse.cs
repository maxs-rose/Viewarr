using Viewarr.Modules.Downloads.Jobs;

namespace Viewarr.Modules.Downloads.Contracts.Responses;

public sealed record DownloadResponse
{
    public required DownloadJobStatus Status { get; init; }
    public string? Name { get; init; }
    public required long TotalLength { get; init; }
    public required long CompletedLength { get; init; }
    public required long DownloadSpeed { get; init; }
    public required int Connections { get; init; }
    public required int Seeders { get; init; }
    public required List<DownloadFileProgress> Files { get; init; }

    public required string Dir { get; init; }

    public required bool IsMetadataDownload { get; init; }
}