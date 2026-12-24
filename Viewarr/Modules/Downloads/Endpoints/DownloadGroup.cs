using FastEndpoints;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class DownloadGroup : Group
{
    public DownloadGroup()
    {
        Configure("downloads", o =>
        {
            o.Description(x => { x.WithTags("Downloads"); });
            o.AllowAnonymous();
        });
    }
}