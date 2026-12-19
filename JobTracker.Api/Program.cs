using System.Text.Json.Serialization;
using JobTracker.Api;
using JobTracker.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Send enums as "Interviewing" instead of 1 in JSON, and accept them that way too.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Dependency injection: whenever an endpoint asks for IJobApplicationRepository, give it this.
// Singleton = one shared instance for the app's lifetime, so the in-memory list survives between requests.
builder.Services.AddSingleton<IJobApplicationRepository, InMemoryJobApplicationRepository>();
builder.Services.AddSingleton<StatsService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapApplicationEndpoints();
app.MapStatsEndpoints();

app.Run();
