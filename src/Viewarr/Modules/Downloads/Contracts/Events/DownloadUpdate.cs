using FastEndpoints;

namespace Viewarr.Modules.Downloads.Contracts.Events;

public sealed record DownloadUpdate(Guid Id) : IEvent;