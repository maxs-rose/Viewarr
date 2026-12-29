using System.Runtime.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public enum TmdbMovieSort
{
    [EnumMember(Value = "popularity.desc")]
    Popularity,

    [EnumMember(Value = "title.asc")]
    TitleAsc,

    [EnumMember(Value = "title.desc")]
    TitleDesc,

    [EnumMember(Value = "primary_release_date.desc")]
    DateDesc,

    [EnumMember(Value = "primary_release_date.asc")]
    DateAsc
}
