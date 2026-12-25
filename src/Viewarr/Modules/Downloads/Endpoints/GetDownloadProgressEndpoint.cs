using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Downloads.Jobs;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class GetDownloadProgressEndpoint(IDownloadManager manager, IJobTracker<DownloadCommand> jobTracker) : EndpointWithoutRequest<Results<Ok<DownloadResult>, NotFound>>
{
    public override void Configure()
    {
        Get("{downloadId:guid}");
        Group<DownloadGroup>();
    }

    public override async Task<Results<Ok<DownloadResult>, NotFound>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<Guid>("downloadId");

        if (!await manager.DownloadExists(id, ct)) return TypedResults.NotFound();

        var result = await jobTracker.GetJobResultAsync<DownloadResult>(id, ct);

        if (result is null) return TypedResults.Ok(new DownloadResult { Status = DownloadJobStatus.Pending });

        Logger.LogInformation("Tracking: {@Result}", result);

        return TypedResults.Ok(result);
    }
}