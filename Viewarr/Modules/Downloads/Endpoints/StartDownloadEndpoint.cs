using System.Buffers.Text;
using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using Viewarr.Modules.Downloads.Contracts.Requests;
using Viewarr.Modules.Downloads.Options;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class StartDownloadEndpoint(IOptions<DownloadConfig> options, DownloadManager manager) : Endpoint<DownloadRequest, Results<Accepted<Guid>, BadRequest<string>>>
{
    private readonly DownloadConfig _config = options.Value;

    public override void Configure()
    {
        Post(string.Empty);
        Group<DownloadGroup>();
        RequestBinder(new Binder());
    }

    public override async Task<Results<Accepted<Guid>, BadRequest<string>>> ExecuteAsync(DownloadRequest req, CancellationToken ct)
    {
        Logger.LogInformation("Req: {@Req}", req);

        switch (req)
        {
            case DirectDownload download:
            {
                var trackingId = await manager.AddUri(download.Link, _config.PathOrDefault(download.OutputDirectory), ct);
                return TypedResults.Accepted($"/api/downloads/{trackingId}", trackingId);
            }
            case TorrentDownload torrent when Base64Url.IsValid(torrent.Torrent):
            {
                var trackingId = await manager.AddTorrent(Base64Url.DecodeFromChars(torrent.Torrent), _config.PathOrDefault(torrent.OutputDirectory), ct);
                return TypedResults.Accepted($"/api/downloads/{trackingId}", trackingId);
            }
        }

        return TypedResults.BadRequest("Could not process download request");
    }

    private sealed class Binder : IRequestBinder<DownloadRequest>
    {
        public async ValueTask<DownloadRequest> BindAsync(BinderContext ctx, CancellationToken ct)
        {
            return await ctx.HttpContext.Request.ReadFromJsonAsync<DownloadRequest>(ctx.SerializerOptions, ct) ?? throw new BadHttpRequestException("Request body is required");
        }
    }
}