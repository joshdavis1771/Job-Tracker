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

        group.MapGet("/", GetAll).WithName("GetApplications");
        group.MapGet("/{id:int}", GetById).WithName("GetApplicationById");
        group.MapPost("/", Create).WithName("CreateApplication");
        group.MapPut("/{id:int}", Update).WithName("UpdateApplication");
        group.MapDelete("/{id:int}", Delete).WithName("DeleteApplication");

        return app;
    }

    public static IEndpointRouteBuilder MapStatsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stats", GetStats).WithTags("Stats").WithName("GetStats");
        return app;
    }

    // TypedResults is the strongly typed version of Results: same responses, but the
    // return type tells OpenAPI exactly which status codes each endpoint can produce.

    // ASP.NET Core fills in the CancellationToken automatically; it fires if the client disconnects.

    private static async Task<Ok<IReadOnlyList<JobApplication>>> GetAll(
        IJobApplicationRepository repo, CancellationToken ct) =>
        TypedResults.Ok(await repo.GetAllAsync(ct));

    private static async Task<Results<Ok<JobApplication>, NotFound>> GetById(
        int id, IJobApplicationRepository repo, CancellationToken ct)
    {
        var application = await repo.GetByIdAsync(id, ct);
        return application is null ? TypedResults.NotFound() : TypedResults.Ok(application);
    }

    private static async Task<Created<JobApplication>> Create(
        JobApplication application, IJobApplicationRepository repo, CancellationToken ct)
    {
        var created = await repo.AddAsync(application, ct);
        return TypedResults.Created($"/api/applications/{created.Id}", created);
    }

    private static async Task<Results<Ok<JobApplication>, NotFound>> Update(
        int id, JobApplication application, IJobApplicationRepository repo, CancellationToken ct)
    {
        // The id in the URL wins over any id in the body.
        application.Id = id;
        return await repo.UpdateAsync(application, ct) ? TypedResults.Ok(application) : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        int id, IJobApplicationRepository repo, CancellationToken ct) =>
        await repo.DeleteAsync(id, ct) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Ok<ApplicationStats>> GetStats(
        IJobApplicationRepository repo, StatsService statsService, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return TypedResults.Ok(statsService.Build(await repo.GetAllAsync(ct), today));
    }
}
