using System.Text.Json;
using System.Text.Json.Serialization;
using FastEndpoints;
using FastEndpoints.OpenApi;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Diagnostics.Tracing;
using OpenTelemetry;
using OpenTelemetry.Trace;
using Serilog;
using Viewarr;
using Viewarr.Extensions;
using Viewarr.Jobs;
using Viewarr.Modules.Downloads;
using Viewarr.Persistance.Models;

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
    .AddJobQueues<JobRecord, JobStorageProvider>()
    .OpenApiDocument(o =>
    {
        o.DocumentName = "viewarr";
        o.Title = "Viewarr API";
        o.Version = "v1";
        o.ShortSchemaNames = true;
        o.UseOneOfForPolymorphism = true;
        o.EnableJWTBearerAuth = false;
        o.AutoTagPathSegmentIndex = 0; // Endpoints and groups set their own tags.
        o.ConfigureOpenApi = x =>
        {
            // Integration endpoints are for other apps, not for clients generated from this spec.
            var shouldInclude = x.ShouldInclude;
            x.ShouldInclude = api => shouldInclude(api)
                                     && !api.ActionDescriptor.EndpointMetadata.OfType<ITagsMetadata>().Any(t => t.Tags.Contains("Integration"));

            // Leave the server address out, so generated clients call the origin they are served from.
            x.AddDocumentTransformer((document, _, _) =>
            {
                document.Servers?.Clear();
                return Task.CompletedTask;
            });
        };
    });

builder
    .AddApplication()
    .AddModules();

builder.Services.AddTracing(x => x.AddConfiguration(builder.Configuration.GetSection("Tracing")));
builder.Services.AddMetrics(x => x.AddConfiguration(builder.Configuration.GetSection("Metrics")));

builder.Services.AddOpenTelemetry()
    .WithMetrics()
    .WithTracing(x => x.AddEntityFrameworkCoreInstrumentation())
    .UseOtlpExporter();

var app = builder.Build();

app.UseFastEndpoints(o =>
{
    o.Endpoints.RoutePrefix = "/api";
    o.Endpoints.ShortNames = true;
    o.Serializer.Options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

app.UseFrontend();

if (app.Environment.IsDevelopment()) app.MapOpenApi();

// Only does something for `--export-openapi-docs true`, which the build passes to write the spec to a file.
await app.ExportOpenApiDocsAndExitAsync("viewarr");

app.UseJobQueues(o =>
{
    o.Warmup();
    o.ExecutionTimeLimit = Timeout.InfiniteTimeSpan;
    DownloadModule.ConfigureJobQueues(o);
});

app.Run();