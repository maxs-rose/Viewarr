using FastEndpoints;
using Viewarr.Modules.Downloads.Jobs;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Jobs;

internal sealed class JobStorageProvider : IJobStorageProvider<JobRecord>, IJobResultProvider, IDownloadManager
{
    private readonly List<JobRecord> _jobs = [];

    public async Task<bool> DownloadExists(Guid id, CancellationToken ct)
    {
        return _jobs.Any(x => x.TrackingID == id);
    }

    public async Task<Guid?> RemoveDownload(Guid id, CancellationToken ct)
    {
        await JobTracker<DownloadCommand>.CancelJobAsync(id, ct);

        var jobDetails = _jobs.FirstOrDefault(x => x.TrackingID == id);

        if (jobDetails is null or { Command: not DownloadCommand }) return null;

        _jobs.Remove(jobDetails);

        return ((DownloadCommand)jobDetails.Command).TrackingID;
    }

    public async Task<DownloadResult?> Download(Guid id, CancellationToken ct)
    {
        return _jobs.Where(x => x.Command is DownloadCommand)
            .Where(x => x.TrackingID == id)
            .Select(x => (DownloadResult?)x.Result)
            .FirstOrDefault();
    }

    public async Task<Dictionary<Guid, DownloadResult>> Downloads(CancellationToken ct)
    {
        return _jobs.Where(x => x.Command is DownloadCommand)
            .ToDictionary(x => x.TrackingID, x => (DownloadResult?)x.Result ?? new DownloadResult { Status = DownloadJobStatus.Pending });
    }

    public Task StoreJobResultAsync<TResult>(Guid trackingId, TResult result, CancellationToken ct)
    {
        _jobs.FirstOrDefault(x => x.TrackingID == trackingId)?.Result = result;
        return Task.CompletedTask;
    }

    public async Task<TResult?> GetJobResultAsync<TResult>(Guid trackingId, CancellationToken ct)
    {
        return (TResult?)_jobs.FirstOrDefault(x => x.TrackingID == trackingId)?.Result;
    }

    public Task StoreJobAsync(JobRecord r, CancellationToken _)
    {
        _jobs.Add(r);
        return Task.CompletedTask;
    }

    public Task<ICollection<JobRecord>> GetNextBatchAsync(PendingJobSearchParams<JobRecord> parameters)
    {
        var result = _jobs
            .Where(parameters.Match.Compile())
            .Take(parameters.Limit)
            .ToList();

        return Task.FromResult<ICollection<JobRecord>>(result);
    }

    public Task MarkJobAsCompleteAsync(JobRecord r, CancellationToken ct)
    {
        _jobs.FirstOrDefault(x => x.TrackingID == r.TrackingID)?.IsComplete = true;
        return Task.CompletedTask;
    }

    public Task CancelJobAsync(Guid trackingId, CancellationToken ct)
    {
        _jobs.FirstOrDefault(x => x.TrackingID == trackingId)?.IsComplete = true;
        _jobs.FirstOrDefault(x => x.TrackingID == trackingId)?.IsCancelled = true;
        return Task.CompletedTask;
    }

    public Task OnHandlerExecutionFailureAsync(JobRecord r, Exception exception, CancellationToken ct)
    {
        _jobs.FirstOrDefault(x => x.TrackingID == r.TrackingID)?.ExecuteAfter = DateTime.UtcNow.AddMinutes(1);
        return Task.CompletedTask;
    }

    public Task PurgeStaleJobsAsync(StaleJobSearchParams<JobRecord> parameters)
    {
        _jobs.RemoveAll(x => parameters.Match.Compile().Invoke(x));
        return Task.CompletedTask;
    }

    public bool DistributedJobProcessingEnabled => false;
}