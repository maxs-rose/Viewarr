using System.Diagnostics;

namespace Viewarr.Telemetry;

internal static class Otel
{
    public const string ActivitySourceName = "Viewarr";
    public const string JobSourceName = $"{ActivitySourceName}.Jobs";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    public static readonly ActivitySource JobActivitySource = new(JobSourceName);
}