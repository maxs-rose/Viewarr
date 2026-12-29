using Viewarr.Options;

namespace Viewarr.Modules.Discover.Options;

public sealed record DiscoverConfig
{
    internal const string ConfigSection = "Discover";

    public TmdbConfig Tmdb { get; set; } = new();
}

public sealed record TmdbConfig
{
    public string ApiKey { get; set; } = string.Empty;

    public int AccountId { get; set; } = 0;

    public string SessionId { get; set; } = string.Empty;

    public HttpProxyConfig? Proxy { get; set; }
}