using System.Text.Json.Serialization;
using JobTracker.Api;
using JobTracker.Api.Data;
using JobTracker.Core;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapApplicationEndpoints();
app.MapStatsEndpoints();

app.Run();
