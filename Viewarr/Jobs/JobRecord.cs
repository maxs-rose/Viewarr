using FastEndpoints;

namespace Viewarr.Jobs;

internal record JobRecord : IJobStorageRecord, IJobResultStorage
{
    public bool IsCancelled { get; set; }
    public object? Result { get; set; }
    public string QueueID { get; set; } = default!;
    public Guid TrackingID { get; set; } = default!;
    public object Command { get; set; } = default!;
    public DateTime ExecuteAfter { get; set; }
    public DateTime ExpireOn { get; set; }
    public bool IsComplete { get; set; }
}