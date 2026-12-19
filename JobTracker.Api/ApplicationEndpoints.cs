using JobTracker.Core;
using Microsoft.AspNetCore.Http.HttpResults;

namespace JobTracker.Api;

public static class ApplicationEndpoints
{
    // An extension method on the app, so Program.cs can just call app.MapApplicationEndpoints().
    public static IEndpointRouteBuilder MapApplicationEndpoints(this IEndpointRouteBuilder app)
    {
        // Like an Express Router mounted at /api/applications
        var group = app.MapGroup("/api/applications").WithTags("Applications");

        group.MapGet("/", GetAll)
            .WithName("GetApplications")
            .WithSummary("List all job applications");

        group.MapGet("/{id:int}", GetById)
            .WithName("GetApplicationById")
            .WithSummary("Get one job application");

        group.MapPost("/", Create)
            .WithName("CreateApplication")
            .WithSummary("Add a job application");

        group.MapPut("/{id:int}", Update)
            .WithName("UpdateApplication")
            .WithSummary("Replace a job application")
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", Delete)
            .WithName("DeleteApplication")
            .WithSummary("Delete a job application")
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    public static IEndpointRouteBuilder MapStatsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stats", GetStats)
            .WithTags("Stats")
            .WithName("GetStats")
            .WithSummary("Totals, response rate, top companies and applications waiting over two weeks");
        return app;
    }

    // TypedResults is the strongly typed version of Results: same responses, but the
    // return type tells OpenAPI exactly which status codes each endpoint can produce.
    // ASP.NET Core fills in the CancellationToken automatically; it fires if the client disconnects.

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.Today);

    private static async Task<Ok<IReadOnlyList<JobApplication>>> GetAll(
        IJobApplicationRepository repo, CancellationToken ct) =>
        TypedResults.Ok(await repo.GetAllAsync(ct));

    private static async Task<Results<Ok<JobApplication>, NotFound>> GetById(
        int id, IJobApplicationRepository repo, CancellationToken ct)
    {
        var application = await repo.GetByIdAsync(id, ct);
        return application is null ? TypedResults.NotFound() : TypedResults.Ok(application);
    }

    private static async Task<Results<Created<JobApplication>, ValidationProblem>> Create(
        CreateApplicationRequest request, IJobApplicationRepository repo, CancellationToken ct)
    {
        var errors = ApplicationRequestValidator.Validate(request, Today());
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var created = await repo.AddAsync(request.ToJobApplication(), ct);
        return TypedResults.Created($"/api/applications/{created.Id}", created);
    }

    private static async Task<Results<Ok<JobApplication>, ValidationProblem>> Update(
        int id, UpdateApplicationRequest request, IJobApplicationRepository repo, CancellationToken ct)
    {
        var errors = ApplicationRequestValidator.Validate(request, Today());
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        // If the id doesn't exist, the repository throws ApplicationNotFoundException,
        // and GlobalExceptionHandler turns it into a 404.
        var application = request.ToJobApplication(id);
        await repo.UpdateAsync(application, ct);
        return TypedResults.Ok(application);
    }

    private static async Task<NoContent> Delete(int id, IJobApplicationRepository repo, CancellationToken ct)
    {
        await repo.DeleteAsync(id, ct);
        return TypedResults.NoContent();
    }

    private static async Task<Ok<ApplicationStats>> GetStats(
        IJobApplicationRepository repo, StatsService statsService, CancellationToken ct) =>
        TypedResults.Ok(statsService.Build(await repo.GetAllAsync(ct), Today()));
}
