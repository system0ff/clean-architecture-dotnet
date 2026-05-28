var builder = DistributedApplication.CreateBuilder(args);

// Create password parameter
var password = builder.AddParameter("postgres-password", secret: true);

// PostgreSQL
var postgres = builder.AddPostgres(
    "postgres",
    password)
    .WithDataVolume();

var moviesdb = postgres.AddDatabase("moviesdb");

// API
builder.AddProject<Projects.MovieManagement_Api>("api")
    .WithReference(moviesdb)
    .WaitFor(moviesdb);

builder.Build().Run();