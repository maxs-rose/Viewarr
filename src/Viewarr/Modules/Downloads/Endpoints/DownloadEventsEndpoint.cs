using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using FastEndpoints;
using Viewarr.Modules.Downloads.Contracts.Responses;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class DownloadEventsEndpoint(IHostApplicationLifetime lifetime) : EndpointWithoutRequest
{
    private static readonly IObservable<DownloadEvent> Heartbeat = Observable.Interval(TimeSpan.FromSeconds(30))
        .Select(_ => new DownloadHeartbeat());

    private static readonly Subject<DownloadEvent> DownloadEvents = new();

    private static readonly IObservable<DownloadEvent> EventStream = DownloadEvents.Merge(Heartbeat);

    public static Task SendEvent(DownloadEvent @event, CancellationToken ct)
    {
        DownloadEvents.OnNext(@event);

        return Task.CompletedTask;
    }

    public override void Configure()
    {
        Get("events");
        Description(o => o.Produces<DownloadEvent>());
        Group<DownloadGroup>();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct, lifetime.ApplicationStopping);

        await Send.EventStreamAsync("download-update", Events(cts.Token), cts.Token);
    }

    private static async IAsyncEnumerable<DownloadEvent> Events([EnumeratorCancellation] CancellationToken ct)
    {
        var channel = Channel.CreateBounded<DownloadEvent>(new BoundedChannelOptions(10)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });

        using var _ = EventStream.Subscribe(e => channel.Writer.TryWrite(e));

        yield return new DownloadHeartbeat();

        await foreach (var @event in channel.Reader.ReadAllAsync(ct))
            yield return @event;
    }
}