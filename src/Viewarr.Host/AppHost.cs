var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddDotnetProject("ViewarrApi", "../Viewarr");

builder.AddViteApp("ViewarrWeb", "../Viewarr.Web")
    .WithPnpm()
    .WithEndpoint("http", endpoint => endpoint.Port = 5173)
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
