using System.Text.Json;
using System.Text.Json.Serialization;
using Refit;
using Viewarr.Modules.Discover.Clients.Models.Sonarr;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Clients;

public interface ISonarrClient
{
    private const string ServerNameProperty = "ServerName";
    private static readonly HttpRequestOptionsKey<SonarrService> ServerName = new(ServerNameProperty);

    [Get("/api")]
    Task<IApiResponse<ApiInfo>> GetApiInfo([Property(ServerNameProperty)] SonarrService server, CancellationToken ct);

    [Get("/api/qualityprofile")]
    Task<IApiResponse<List<QualityProfile>>> QualityProfiles([Property(ServerNameProperty)] SonarrService server, CancellationToken ct);

    [Get("/api/rootfolder")]
    Task<IApiResponse<List<RootFolder>>> RootFolders([Property(ServerNameProperty)] SonarrService server, CancellationToken ct);

    [Get("/api/series/lookup")]
    Task<IApiResponse<List<SeriesLookup>>> SeriesLookup(
        [Property(ServerNameProperty)] SonarrService server,
        SeriesLookupQuery query,
        CancellationToken ct);

    [Get("/api/series")]
    Task<IApiResponse<List<Series>>> GetSeries(
        [Property(ServerNameProperty)] SonarrService server,
        [Query] int? tvdbId,
        CancellationToken ct);

    [Post("/api/series")]
    Task<IApiResponse<Series>> SeriesAdd(
        [Property(ServerNameProperty)] SonarrService server,
        [Body] Series query,
        CancellationToken ct);

    [Put("/api/series/{id}")]
    Task<IApiResponse<Series>> SeriesUpdate(
        [Property(ServerNameProperty)] SonarrService server,
        int id,
        [Body] Series query,
        CancellationToken ct);

    internal sealed class Server : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (!request.Options.TryGetValue(ServerName, out var service))
                throw new InvalidOperationException("Sonarr server name is required");

            var reqUrl = request.RequestUri!.PathAndQuery;

            if (!string.IsNullOrWhiteSpace(service.Version) && reqUrl.StartsWith("/api/"))
                reqUrl = $"/api/{service.Version}{reqUrl[4..]}";

            request.RequestUri = new Uri($"{service.Hostname.AbsoluteUri.TrimEnd("/")}{reqUrl}");
            request.Headers.Add("X-Api-Key", service.ApiKey);

            return await base.SendAsync(request, ct);
        }
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ApiInfo))]
[JsonSerializable(typeof(List<QualityProfile>))]
[JsonSerializable(typeof(List<SeriesLookup>))]
[JsonSerializable(typeof(List<RootFolder>))]
[JsonSerializable(typeof(List<Series>))]
[JsonSerializable(typeof(Series))]
internal sealed partial class SonarrClientContext : JsonSerializerContext;