using System.Text.Json.Serialization;
using JobTracker.Api;
using JobTracker.Api.Data;
using JobTracker.Core;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Job Tracker API";
    document.Info.Description =
        "Track job applications (company, role, status, dates, salary range and notes) " +
        "and get stats like response rate and which applications are waiting on a reply.";
    return Task.CompletedTask;
}));

// Send enums as "Interviewing" instead of 1 in JSON, and accept them that way too.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// The connection string lives in appsettings.json under ConnectionStrings:JobTracker.
var connectionString = builder.Configuration.GetConnectionString("JobTracker")
    ?? throw new InvalidOperationException("Connection string 'JobTracker' is missing.");
builder.Services.AddDbContext<JobTrackerDbContext>(options => options.UseSqlite(connectionString));

// Dependency injection: whenever an endpoint asks for IJobApplicationRepository, give it this.
// Scoped = a new instance per HTTP request, matching the DbContext's lifetime.
// The endpoints didn't change at all when we swapped from the in-memory version: that's the payoff of the interface.
builder.Services.AddScoped<IJobApplicationRepository, EfJobApplicationRepository>();
builder.Services.AddSingleton<StatsService>();

// Error responses use the standard ProblemDetails JSON shape, and exceptions are handled in one place.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// CORS: let a browser front end on another origin (e.g. a React/Vite dev server) call this API.
// The allowed origins come from appsettings.json, so they can change per environment.
const string FrontEndCorsPolicy = "FrontEnd";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy(FrontEndCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// Catches exceptions thrown anywhere below and passes them to GlobalExceptionHandler,
// so clients never see a stack trace.
app.UseExceptionHandler();

// Turns empty error responses (like a bare 404) into ProblemDetails JSON too.
app.UseStatusCodePages();

// Create the database and apply any pending migrations on startup,
// so anyone cloning the repo can just `dotnet run`.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<JobTrackerDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();
app.UseCors(FrontEndCorsPolicy);

// API docs: the OpenAPI document at /openapi/v1.json, and an interactive Scalar UI at /scalar
// where reviewers can try every endpoint in the browser. Left on in every environment on purpose,
// because this is a portfolio project meant to be explored.
app.MapOpenApi();
app.MapScalarApiReference(options => options
    .WithTitle("Job Tracker API")
    .WithTheme(ScalarTheme.Purple)
    .ExpandAllTags()
    // Keep the page focused on this API: no Scalar toolbar/promos or AI add-ons.
    .HideDeveloperTools()
    .DisableAgent()
    .HideOpenInAiLinks());

// Visiting the root URL takes you straight to the docs.
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

app.MapApplicationEndpoints();
app.MapStatsEndpoints();

app.Run();
