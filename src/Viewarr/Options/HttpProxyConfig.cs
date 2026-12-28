namespace Viewarr.Options;

public sealed record HttpProxyConfig
{
    internal const string ConfigSection = "HttpProxy";

    public string? Address { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public bool? BypassOnLocal { get; set; } = true;
    public List<string>? BypassList { get; set; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Address);
}