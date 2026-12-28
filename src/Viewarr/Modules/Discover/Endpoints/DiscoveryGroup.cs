using FastEndpoints;

namespace Viewarr.Modules.Discover.Endpoints;

internal sealed class DiscoveryGroup : Group
{
    public DiscoveryGroup()
    {
        Configure("/discovery", o =>
        {
            o.Description(x => { x.WithTags("Discovery"); });
            o.AllowAnonymous();
        });
    }
}