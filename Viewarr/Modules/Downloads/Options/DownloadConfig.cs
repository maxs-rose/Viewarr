namespace Viewarr.Modules.Downloads.Options;

public sealed record DownloadConfig
{
    internal const string ConfigSection = "Downlaods";

    public required string DefaultPath { get; set; }
    public List<string> ExcludedExtensions { get; set; } = [];
}