using Viewarr.Options;

namespace Viewarr.Modules.Discover.Options;

public sealed record DiscoverConfig
{
    internal const string ConfigSection = "Discover";

    public TmdbConfig Tmdb { get; set; } = new();
    public SonarrConfig Sonarr { get; set; } = new();
}

public sealed record TmdbConfig
{
    public string ApiKey { get; set; } = string.Empty;

    public HttpProxyConfig? Proxy { get; set; }
}

public sealed record SonarrConfig
{
    public string ApiKey { get; set; } = string.Empty;

    public HttpProxyConfig? Proxy { get; set; }
}