using FastEndpoints;
using Viewarr.Modules.Downloads.Contracts.Events;
using Viewarr.Modules.Downloads.Contracts.Responses;
using Viewarr.Modules.Downloads.Endpoints;

namespace Viewarr.Modules.Downloads.Consumers;

public sealed class DownloadUpdatedHandler(ILogger<DownloadUpdatedHandler> logger) : IEventHandler<DownloadUpdate>
{
    public Task HandleAsync(DownloadUpdate @event, CancellationToken ct)
    {
        return DownloadEventsEndpoint.SendEvent(new DownloadProgressUpdated(@event.Id), ct);
    }
}