using System.Net;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Viewarr.Jobs;
using Viewarr.Modules.Discover.Clients;
using Viewarr.Modules.Discover.Clients.Models.Sonarr;
using Viewarr.Modules.Discover.Endpoints.Tmdb;
using Viewarr.Modules.Discover.Persistance.Models;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Jobs;

public sealed record SonarrSync : TracedJob, ICommand;

public sealed class SonarrSyncJob(
    ILogger<SonarrSyncJob> logger,
    ISonarrClient client,
    ITmdbClient tmdb,
    IServiceScopeFactory scopeFactory
) : ICommandHandler<SonarrSync>
{
    private const int AnimeKeywordId = 210024;

    public async Task ExecuteAsync(SonarrSync _, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IDiscoverDbContext>();

        await SyncNewRequests(dbContext, ct);
    }

    private async Task SyncNewRequests(IDiscoverDbContext dbContext, CancellationToken ct)
    {
        await foreach (var request in dbContext.MediaRequests
                           .Include(x => x.Service)
                           .Where(x => x.Type == MediaType.Tv)
                           .AsAsyncEnumerable()
                           .WithCancellation(ct))
        {
            var existing = await client.GetSeries(request.Service, request.TvdbId, ct);

            if (existing.StatusCode == HttpStatusCode.NotFound || (existing.IsSuccessfulWithContent && existing.Content.Count == 0))
                await AddSeries(request, ct);
            else if (existing.IsSuccessfulWithContent)
                await UpdateExistingSeries(existing.Content.Single(), request, ct);
        }

        await dbContext.SaveChangesAsync(ct);
    }

    private async Task AddSeries(MediaRequest request, CancellationToken ct)
    {
        var lookup = await client.SeriesLookup(request.Service, new SeriesLookupQuery { TmdbId = request.TmdbId }, ct);

        if (!lookup.IsSuccessfulWithContent || lookup.Content.Count != 1) return;

        var keywords = await tmdb.KeywordsTv(request.TmdbId, ct);

        if (!keywords.IsSuccessfulWithContent)
        {
            logger.LogWarning(keywords.Error, "Failed to get keywords for {Title}", request.Title);
            return;
        }

        var isAnime = keywords.Content.Results.Any(x => x.Id == AnimeKeywordId);

        var add = new Series
        {
            TvdbId = request.TvdbId,
            Monitored = true,
            Title = request.Title,
            Path = request.FolderPath,
            QualityProfileId = request.QualityProfile,
            SeasonFolder = true,
            SeriesType = isAnime ? "anime" : "standard",
            MonitorNewItems = "all",
            Seasons = request.Seasons.Count > 0
                ? [..lookup.Content.Single().Seasons.Select(x => x with { Monitored = request.Seasons.Contains(x.SeasonNumber) || request.Seasons.Count == 0 })]
                : [..lookup.Content.Single().Seasons.Select(x => x with { Monitored = true })]
        };

        var res = await client.SeriesAdd(request.Service, add, ct);

        if (!res.IsSuccessfulWithContent)
        {
            logger.LogWarning(res.Error, "Failed to add series {@Series}: {@Req}", request, add);
            return;
        }

        request.SonarrId = res.Content!.Id;
    }

    private async Task UpdateExistingSeries(Series series, MediaRequest request, CancellationToken ct)
    {
        var update = new Series
        {
            Id = series.Id,
            TvdbId = request.TvdbId,
            Monitored = series.Monitored,
            Title = request.Title,
            Path = request.FolderPath,
            QualityProfileId = request.QualityProfile,
            SeasonFolder = series.SeasonFolder,
            SeriesType = series.SeriesType,
            MonitorNewItems = series.MonitorNewItems,
            Seasons = request.Seasons.Count > 0
                ? [..series.Seasons.Select(x => x with { Monitored = x.Monitored || request.Seasons.Contains(x.SeasonNumber) || request.Seasons.Count == 0 })]
                : [..series.Seasons.Select(x => x with { Monitored = true })]
        };

        var res = await client.SeriesUpdate(request.Service, series.Id, update, ct);

        if (!res.IsSuccessfulWithContent)
        {
            logger.LogWarning(res.Error, "Failed to update series {@Series}: {@Update}", request, update);
            return;
        }

        request.SonarrId = res.Content!.Id;
    }
}