namespace Viewarr.Modules.Discover.Clients.Models.Sonarr;

public sealed record Series
{
    public int Id { get; init; } = 0;
    public required int TvdbId { get; init; }
    public required bool Monitored { get; init; }
    public required int QualityProfileId { get; init; }
    public required string Title { get; init; }
    public required string Path { get; init; }
    public bool SeasonFolder { get; init; }
    public string? SeriesType { get; init; }
    public string? MonitorNewItems { get; init; }
    public SeriesAddOptions AddOptions { get; init; } = new();

    public List<Season> Seasons { get; init; } = [];
}

public sealed record SeriesAddOptions
{
    public bool IgnoreEpisodesWithFiles { get; init; } = true;
    public bool SearchForMissingEpisodes { get; init; } = true;
}

public sealed record Season
{
    public required int SeasonNumber { get; init; }
    public required bool Monitored { get; init; }
}