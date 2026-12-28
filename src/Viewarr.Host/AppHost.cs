var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddSqlite("Sqlite", databaseFileName: "viewarr.db");

var tmdb = builder.AddExternalService("Tmdb", "https://api.themoviedb.org");

var api = builder.AddDotnetProject("ViewarrApi", "../Viewarr")
    .WaitFor(db)
    .WithReference(db, "Database")
    .WithReference(tmdb)
    .WithEnvironment("OTEL_DOTNET_EXPERIMENTAL_EFCORE_ENABLE_TRACE_DB_QUERY_PARAMETERS", "true")
    .WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database");

builder.AddViteApp("ViewarrWeb", "../Viewarr.Web")
    .WithPnpm()
    .WithEndpoint("http", endpoint => endpoint.Port = 5173)
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();