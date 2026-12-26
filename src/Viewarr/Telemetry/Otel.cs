using System.Diagnostics;

namespace Viewarr.Telemetry;

internal static class Otel
{
    private const string ActivitySourceName = "Viewarr";
    private const string JobSourceName = $"{ActivitySourceName}.Jobs";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    public static readonly ActivitySource JobActivitySource = new(JobSourceName);
}