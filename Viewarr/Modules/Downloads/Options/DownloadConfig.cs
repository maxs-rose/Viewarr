namespace Viewarr.Modules.Downloads.Options;

public sealed record DownloadConfig
{
    internal const string ConfigSection = "Downloads";

    public required string DefaultPath { get; set; }
    public required string DhtStatePath { get; set; }
    public short? DhtListenPort { get; set; } = null;

    public List<string> ExcludedExtensions { get; set; } = [];

    public string PathOrDefault(string? path)
    {
        return string.IsNullOrWhiteSpace(path) ? DefaultPath : path;
    }
}