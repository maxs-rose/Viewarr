namespace Viewarr.Modules.Discover.Persistance.Models;

public closed class Service
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required Uri Hostname { get; set; }
    public required string ApiKey { get; set; }
}

public sealed class SonarrService : Service
{
    public string Version { get; set; } = string.Empty;
}

public sealed class JellyfinService : Service;