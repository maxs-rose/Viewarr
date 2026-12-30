using System.Text.Json.Serialization;
using Destructurama.Attributed;

namespace Viewarr.Modules.Discover.Contracts.Requests;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type", InferClosedTypePolymorphism = true)]
public closed record UpdateServiceRequest
{
    public required string Name { get; set; }
    public required Uri Hostname { get; set; }

    [NotLogged]
    public required string ApiKey { get; set; }
}

public closed record UpdateSonarrServiceRequest : UpdateServiceRequest;

public closed record UpdateJellyfinServiceRequest : UpdateServiceRequest;
