var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("ViewarrApi", "../Viewarr");

builder.Build().Run();