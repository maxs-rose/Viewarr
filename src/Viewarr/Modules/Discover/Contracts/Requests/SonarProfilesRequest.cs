using FastEndpoints;

namespace Viewarr.Modules.Discover.Contracts.Requests;

public sealed record SonarProfilesRequest
{
    [QueryParam]
    public string Server { get; init; } = string.Empty;
}