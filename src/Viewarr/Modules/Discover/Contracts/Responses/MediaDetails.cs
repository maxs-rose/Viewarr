using System.Text.Json.Serialization;
using Viewarr.Modules.Discover.Clients.Models.Tmdb;

namespace Viewarr.Modules.Discover.Contracts.Responses;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type", InferClosedTypePolymorphism = true)]
public closed record MediaDetails
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public string? OriginalTitle { get; init; }
    public string? Overview { get; init; }
    public string? Tagline { get; init; }
    public string? Status { get; init; }
    public string? ReleaseDate { get; init; }
    public string? BackdropPath { get; init; }
    public string? PosterPath { get; init; }
    public string? OriginalLanguage { get; init; }
    public double VoteAverage { get; init; }
    public int VoteCount { get; init; }
    public bool InWatchlist { get; init; }
    public bool Requested { get; init; }
    public List<Genre> Genres { get; init; } = [];
}

public sealed record MediaDetailsTv : MediaDetails
{
    public required int NumberOfSeasons { get; init; }
    public required int NumberOfEpisodes { get; init; }
    public required List<SeasonResponse> Seasons { get; init; }
}

public sealed record MediaDetailsMovie : MediaDetails
{
    public int? Runtime { get; init; }
}