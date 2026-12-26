namespace Viewarr.Extensions;

public static class WebApplicationExtensions
{
    public static void UseFrontend(this WebApplication app)
    {
        if (!app.Environment.WebRootFileProvider.GetFileInfo("index.html").Exists) return;

        var options = new StaticFileOptions
        {
            OnPrepareResponse = x => x.Context.Response.Headers.CacheControl =
                x.Context.Request.Path.StartsWithSegments("/assets") ? "public, max-age=31536000, immutable" : "no-cache"
        };

        app.UseStaticFiles(options);
        app.MapFallback("/api/{**path}", () => Results.NotFound()).ExcludeFromDescription();
        app.MapFallbackToFile("index.html", options);
    }
}