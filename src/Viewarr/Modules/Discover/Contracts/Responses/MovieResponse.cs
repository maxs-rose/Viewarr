namespace Viewarr.Modules.Discover.Contracts.Responses;

public sealed record MovieResponse
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public string? ReleaseDate { get; init; }
    public string? BackdropPath { get; init; }
    public string? PosterPath { get; init; }
}
