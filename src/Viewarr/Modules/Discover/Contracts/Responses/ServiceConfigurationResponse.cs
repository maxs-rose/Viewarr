using System.Text.Json.Serialization;
using Destructurama.Attributed;

namespace Viewarr.Modules.Discover.Contracts.Responses;

public closed record ServiceConfigurationResponse
{
    public required string Name { get; set; }
    public required Uri Hostname { get; set; }

    [NotLogged]
    public required string ApiKey { get; set; }
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type", InferClosedTypePolymorphism = true)]
public sealed record SonarrServiceConfigurationResponse : ServiceConfigurationResponse;

public sealed record JellyfinServiceConfigurationResponse : ServiceConfigurationResponse;
