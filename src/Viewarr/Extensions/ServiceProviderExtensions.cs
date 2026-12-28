using System.Net;
using Microsoft.Extensions.Options;
using Viewarr.Options;

namespace Viewarr.Extensions;

internal static class ServiceProviderExtensions
{
    public static SocketsHttpHandler UseProxy(this IServiceProvider services, Func<IServiceProvider, HttpProxyConfig?>? configProvider = null)
    {
        var config = configProvider?.Invoke(services) ?? services.GetRequiredService<IOptions<HttpProxyConfig>>().Value;

        if (!config.IsConfigured)
            return new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5)
            };

        var webProxy = new WebProxy(config.Address)
        {
            BypassProxyOnLocal = config.BypassOnLocal ?? false,
            BypassList = [..config.BypassList ?? []]
        };

        if (!string.IsNullOrWhiteSpace(config.Username))
            webProxy.Credentials = new NetworkCredential(config.Username, config.Password);

        return new SocketsHttpHandler
        {
            Proxy = webProxy,
            UseProxy = true,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };
    }
}