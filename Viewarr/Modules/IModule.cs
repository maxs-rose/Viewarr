using FastEndpoints;

namespace Viewarr.Modules;

public interface IModule
{
    static abstract void AddModule(IHostApplicationBuilder builder);

    static virtual void ConfigureJobQueues(JobQueueOptions _)
    {
    }
}