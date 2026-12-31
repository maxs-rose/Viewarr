using Viewarr.Modules.Discover.Endpoints.Tmdb;

namespace Viewarr.Modules.Discover.Persistance.Models;

public sealed class MediaRequest
{
    public MediaType Type { get; set; }
    public int TmdbId { get; set; }
    public int TvdbId { get; set; }

    public required SonarrService Service { get; set; }
    public int SonarrId { get; set; }
    public int QualityProfile { get; set; }
    public string FolderPath { get; set; } = string.Empty;

    public ICollection<int> Seasons { get; set; } = [];

    public DateTime AddedDate { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? ReleaseDate { get; set; }
    public string? PosterPath { get; set; }
}