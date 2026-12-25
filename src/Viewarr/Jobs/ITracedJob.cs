using System.Diagnostics;
using Destructurama.Attributed;

namespace Viewarr.Jobs;

public abstract record TracedJob
{
    [NotLogged]
    public string? TraceParent { get; } = Activity.Current?.Id;

    [NotLogged]
    public string? TraceState { get; } = Activity.Current?.TraceStateString;
}