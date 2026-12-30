using Riok.Mapperly.Abstractions;
using Viewarr.Modules.Discover.Contracts.Responses;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class ServiceMapper
{
    [MapDerivedType<SonarrService, SonarrServiceConfigurationResponse>]
    [MapDerivedType<JellyfinService, JellyfinServiceConfigurationResponse>]
    public static partial ServiceConfigurationResponse ToResponse(this Service service);
}
