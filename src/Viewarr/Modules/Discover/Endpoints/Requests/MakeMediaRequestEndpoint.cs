using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Endpoints.Tmdb;
using Viewarr.Modules.Discover.Jobs;
using Viewarr.Modules.Discover.Services;

namespace Viewarr.Modules.Discover.Endpoints.Requests;

public sealed record MediaRequest(MediaType Type, int TmdbId, string Service, int QualityProfile)
{
    public int? Season { get; set; }
}

public sealed class MakeMediaRequestEndpoint(
    SonarrService sonarr,
    TmdbService tmdb,
    IDiscoverDbContext dbContext
) : Endpoint<MediaRequest, Results<Accepted, NotFound, BadRequest<string>>>
{
    public override void Configure()
    {
        Post("/requests/media");
        Group<DiscoveryGroup>();
    }

    public override async Task<Results<Accepted, NotFound, BadRequest<string>>> ExecuteAsync(MediaRequest req, CancellationToken ct)
    {
        var result = req.Type switch
        {
            MediaType.Tv => await TvRequest(req, ct),
            MediaType.Movie => await MovieRequest(),
            _ => throw new ArgumentOutOfRangeException()
        };

        await new SonarrSync().QueueJobAsync(expireOn: DateTime.UtcNow.AddMinutes(5), ct: ct);

        return result;
    }

    private async Task<Results<Accepted, NotFound, BadRequest<string>>> TvRequest(MediaRequest req, CancellationToken ct)
    {
        var existing = await FindRequest(req, ct);

        if (existing is not null) return await AddSeason(existing, req.Season, ct);

        if (!await sonarr.IsProfile(req.Service, req.QualityProfile, ct)) return TypedResults.BadRequest("Invalid quality profile for server");

        var lookup = await sonarr.Lookup(req.Service, req.TmdbId, ct);

        Logger.LogInformation("Sonarr data: {@Res}", lookup);

        if (lookup is null or { Count: 0 }) return TypedResults.NotFound();
        if (lookup.Count > 1) return TypedResults.BadRequest("Multiple ids matched");

        var sonarrData = lookup.Single();

        var tmdbData = await tmdb.GetDetails(MediaType.Tv, req.TmdbId, ct);

        if (tmdbData is null) return TypedResults.NotFound();

        var path = await sonarr.SeriesPath(req.Service, sonarrData.Folder, ct);

        if (path is null) return TypedResults.BadRequest("No root folder found on server");

        var request = new Persistance.Models.MediaRequest
        {
            Type = MediaType.Tv,
            TmdbId = tmdbData.Id,
            TvdbId = sonarrData.TvdbId,
            Service = (await sonarr.Service(req.Service, ct))!,
            QualityProfile = req.QualityProfile,
            FolderPath = path,
            Seasons = req.Season is { } season ? [season] : [],
            AddedDate = DateTime.UtcNow,
            Title = tmdbData.Title,
            ReleaseDate = tmdbData.ReleaseDate,
            PosterPath = tmdbData.PosterPath
        };

        dbContext.MediaRequests.Add(request);

        await dbContext.SaveChangesAsync(ct);
        tmdb.ClearDetails(request.Type, request.TmdbId);

        return TypedResults.Accepted((string?)null);
    }

    private Task<Persistance.Models.MediaRequest?> FindRequest(MediaRequest req, CancellationToken ct)
    {
        return dbContext.MediaRequests.FirstOrDefaultAsync(
            x => x.TmdbId == req.TmdbId && x.Type == req.Type && x.Service.Name == req.Service, ct);
    }

    private async Task<Accepted> AddSeason(Persistance.Models.MediaRequest request, int? season, CancellationToken ct)
    {
        if (season is { } number)
        {
            if (!request.Seasons.Contains(number)) request.Seasons.Add(number);
        }
        else
        {
            request.Seasons.Clear();
        }

        if (await dbContext.SaveChangesAsync(ct) > 0) tmdb.ClearDetails(request.Type, request.TmdbId);

        return TypedResults.Accepted((string?)null);
    }

    private async Task<Results<Accepted, NotFound, BadRequest<string>>> MovieRequest()
    {
        return TypedResults.BadRequest("Movie requests are not yet implemented");
    }
}