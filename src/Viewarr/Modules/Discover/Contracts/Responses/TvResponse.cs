namespace Viewarr.Modules.Discover.Contracts.Responses;

public sealed record TvResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? FirstAirDate { get; init; }
    public string? BackdropPath { get; init; }
    public string? PosterPath { get; init; }
}
