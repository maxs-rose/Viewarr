using System.Runtime.Serialization;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public enum TmdbTvSort
{
    [EnumMember(Value = "popularity.desc")]
    Popularity,

    [EnumMember(Value = "name.asc")]
    TitleAsc,

    [EnumMember(Value = "name.desc")]
    TitleDesc,

    [EnumMember(Value = "first_air_date.desc")]
    DateDesc,

    [EnumMember(Value = "first_air_date.asc")]
    DateAsc
}
