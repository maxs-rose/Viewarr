using System.Text.Json;
using System.Text.Json.Serialization;
using FastEndpoints;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Diagnostics.Tracing;
using OpenTelemetry;
using Serilog;
using Viewarr;
using Viewarr.Extensions;
using Viewarr.Jobs;
using Viewarr.Modules.Downloads;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

builder.Services
    .Configure<JsonOptions>(o =>
    {
        o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    })
    .AddFastEndpoints(DiscoveredTypes.All)
    .AddJobQueues<JobRecord, JobStorageProvider>();

builder
    .AddApplication()
    .AddModules();

builder.Services.AddTracing(x => x.AddConfiguration(builder.Configuration.GetSection("Tracing")));
builder.Services.AddMetrics(x => x.AddConfiguration(builder.Configuration.GetSection("Metrics")));

builder.Services.AddOpenTelemetry()
    .WithMetrics()
    .WithTracing()
    .UseOtlpExporter();

var app = builder.Build();

app.UseFastEndpoints(o =>
{
    o.Endpoints.RoutePrefix = "/api";
    o.Serializer.Options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

app.UseJobQueues(o =>
{
    o.Warmup();
    o.ExecutionTimeLimit = Timeout.InfiniteTimeSpan;
    DownloadModule.ConfigureJobQueues(o);
});

app.Run();