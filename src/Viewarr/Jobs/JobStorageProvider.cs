using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Downloads.Jobs;
using Viewarr.Modules.Downloads.Services;
using Viewarr.Persistance;
using Viewarr.Persistance.Models;

namespace Viewarr.Jobs;

internal sealed class JobStorageProvider(IDbContextFactory<ViewarrDbContext> contextFactory) : IJobStorageProvider<JobRecord>, IJobResultProvider, IDownloadManager
{
    private const int MaxFailures = 5;

    private static readonly string DownloadJobQueue = $"{typeof(DownloadCommand).FullName}";

    public async Task<bool> DownloadExists(Guid id, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        return await db.Jobs
            .Where(x => x.CommandType == DownloadJobQueue)
            .AnyAsync(x => x.TrackingID == id, ct);
    }

    public async Task<Guid?> RemoveDownload(Guid id, CancellationToken ct)
    {
        await JobTracker<DownloadCommand>.CancelJobAsync(id, ct);

        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var jobDetails = await db.Jobs
            .Where(x => x.CommandType == DownloadJobQueue)
            .FirstOrDefaultAsync(x => x.TrackingID == id, ct);

        if (jobDetails is null) return null;

        db.Jobs.Remove(jobDetails);
        await db.SaveChangesAsync(ct);

        return jobDetails.GetCommand<DownloadCommand>().TrackingID;
    }

    public async Task<DownloadResult?> Download(Guid id, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var job = await db.Jobs
            .Where(x => x.CommandType == DownloadJobQueue)
            .FirstOrDefaultAsync(x => x.TrackingID == id, ct);

        return job?.GetResult<DownloadResult>();
    }

    public async Task<Dictionary<Guid, DownloadResult>> Downloads(CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var jobs = await db.Jobs
            .Where(x => x.CommandType == DownloadJobQueue)
            .ToListAsync(ct);

        return jobs.ToDictionary(x => x.TrackingID, x => x.GetResult<DownloadResult>() ?? new DownloadResult { Status = DownloadJobStatus.Pending });
    }

    public async Task StoreJobResultAsync<TResult>(Guid trackingId, TResult result, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var job = await db.Jobs.FirstOrDefaultAsync(x => x.TrackingID == trackingId, ct);

        if (job is null) return;

        job.SetResult(result);
        await db.SaveChangesAsync(ct);
    }

    public async Task<TResult?> GetJobResultAsync<TResult>(Guid trackingId, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var job = await db.Jobs.FirstOrDefaultAsync(x => x.TrackingID == trackingId, ct);

        return job is null ? default : job.GetResult<TResult>();
    }

    public async Task StoreJobAsync(JobRecord r, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        db.Jobs.Add(r);
        await db.SaveChangesAsync(ct);
    }

    public async Task<ICollection<JobRecord>> GetNextBatchAsync(PendingJobSearchParams<JobRecord> parameters)
    {
        await using var db = await contextFactory.CreateDbContextAsync(parameters.CancellationToken);

        return await db.Jobs
            .Where(parameters.Match)
            .Take(parameters.Limit)
            .ToListAsync(parameters.CancellationToken);
    }

    public async Task MarkJobAsCompleteAsync(JobRecord r, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var job = await db.Jobs.FirstOrDefaultAsync(x => x.TrackingID == r.TrackingID, ct);

        if (job is null) return;

        job.IsComplete = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task CancelJobAsync(Guid trackingId, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var job = await db.Jobs.FirstOrDefaultAsync(x => x.TrackingID == trackingId, ct);

        if (job is null) return;

        job.IsComplete = true;
        job.IsCancelled = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task OnHandlerExecutionFailureAsync(JobRecord r, Exception exception, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);

        var job = await db.Jobs.FirstOrDefaultAsync(x => x.TrackingID == r.TrackingID, ct);

        if (job is null) return;

        job.ExecuteAfter = DateTime.UtcNow.AddMinutes(1);

        if (exception is not OperationCanceledException && ++job.FailureCount >= MaxFailures)
            job.IsComplete = true;

        await db.SaveChangesAsync(ct);
    }

    public async Task PurgeStaleJobsAsync(StaleJobSearchParams<JobRecord> parameters)
    {
        await using var db = await contextFactory.CreateDbContextAsync(parameters.CancellationToken);

        var jobs = await db.Jobs
            .Where(parameters.Match)
            .Where(x => x.CommandType != DownloadJobQueue || x.IsCancelled)
            .ToListAsync(parameters.CancellationToken);

        db.Jobs.RemoveRange(jobs);
        await db.SaveChangesAsync(parameters.CancellationToken);
    }

    public bool DistributedJobProcessingEnabled => false;
}