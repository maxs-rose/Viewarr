using System.Diagnostics;
using FastEndpoints;
using Viewarr.Telemetry;

namespace Viewarr.Jobs;

internal sealed class TracedJobMiddleware<TCommand, TResult> : ICommandMiddleware<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    public async Task<TResult> ExecuteAsync(TCommand command, CommandDelegate<TResult> next, CancellationToken ct)
    {
        if (command is not TracedJob traced || !ActivityContext.TryParse(traced.TraceParent, traced.TraceState, out var context))
            return await next();

        using var activity = Otel.JobActivitySource.StartActivity(typeof(TCommand).Name, ActivityKind.Consumer, context);
        try
        {
            return await next();
        }
        catch (Exception e)
        {
            activity?.SetStatus(ActivityStatusCode.Error, e.Message);
            activity?.AddException(e);
            throw;
        }
    }
}