using System.Text.Json.Serialization;
using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Viewarr.Modules.Downloads.Jobs;

namespace Viewarr.Modules.Downloads.Endpoints;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(DirectDownload), nameof(DirectDownload))]
public closed record DownloadRequest(string OutputDirectory);

public sealed record DirectDownload(string Link, string OutputDirectory) : DownloadRequest(OutputDirectory);

public sealed class StartDownloadEndpoint : Endpoint<DownloadRequest, Accepted<Guid>>
{
    public override void Configure()
    {
        Post(string.Empty);
        Group<DownloadGroup>();
        RequestBinder(new DownloadBinder());
    }

    public override async Task<Accepted<Guid>> ExecuteAsync(DownloadRequest req, CancellationToken ct)
    {
        Logger.LogInformation("Req: {@Req}", req);

        switch (req)
        {
            case DirectDownload download:
                var trackingId = await new DownloadCommand(DownloadType.Direct, download.Link, download.OutputDirectory).QueueJobAsync(ct: ct);
                return TypedResults.Accepted($"/api/downloads/{trackingId}", trackingId);
            default:
                throw new BadHttpRequestException("Unhanded request type");
        }
    }

    private sealed class DownloadBinder : IRequestBinder<DownloadRequest>
    {
        public async ValueTask<DownloadRequest> BindAsync(BinderContext ctx, CancellationToken ct)
        {
            return await ctx.HttpContext.Request.ReadFromJsonAsync<DownloadRequest>(ctx.SerializerOptions, ct) ?? throw new BadHttpRequestException("Request body is required");
        }
    }
}