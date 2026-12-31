namespace Viewarr.Modules.Discover.Contracts.Responses;

public sealed record SeasonResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int SeasonNumber { get; init; }
    public required int EpisodeCount { get; init; }
    public string? AirDate { get; init; }
    public required bool InWatchlist { get; init; }
    public required bool Requested { get; init; }
}

public sealed record EpisodeResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int EpisodeNumber { get; init; }
    public string? Overview { get; init; }
    public string? AirDate { get; init; }
    public int? Runtime { get; init; }
    public string? StillPath { get; init; }
}