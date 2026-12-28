namespace Viewarr.Modules.Discover.Contracts.Requests;

public enum DiscoverSort
{
    Popularity,
    TitleAsc,
    TitleDesc,
    DateDesc,
    DateAsc
}

public enum TvStatus
{
    ReturningSeries,
    Planned,
    InProduction,
    Ended,
    Canceled,
    Pilot
}

public enum TvLanguage
{
    En,
    Es,
    Fr,
    De,
    Ja,
    Ko
}

public enum TvRating
{
    NR,
    TVY,
    TVY7,
    TVG,
    TVPG,
    TV14,
    TVMA
}

public enum WatchRegion
{
    US,
    CA,
    GB,
    AU
}