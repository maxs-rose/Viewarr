using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Sonarr;

public sealed record QualityProfile(int Id, string Name);

public sealed record SeriesLookupQuery
{
    public int? TmdbId { private get; set; } = null;

    [Query]
    public string Term
    {
        get
        {
            if (TmdbId.HasValue)
                return $"tmdbid:{TmdbId.Value}";

            return string.Empty;
        }
    }
}

public sealed record SeriesLookup(
    int TmdbId,
    int TvdbId,
    string Folder)
{
    public string? SeriesType { get; set; }
    public List<Season> Seasons { get; init; } = [];
}