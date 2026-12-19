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

    private static Ok<IReadOnlyList<JobApplication>> GetAll(IJobApplicationRepository repo) =>
        TypedResults.Ok(repo.GetAll());

    private static Results<Ok<JobApplication>, NotFound> GetById(int id, IJobApplicationRepository repo)
    {
        var application = repo.GetById(id);
        return application is null ? TypedResults.NotFound() : TypedResults.Ok(application);
    }

    private static Created<JobApplication> Create(JobApplication application, IJobApplicationRepository repo)
    {
        var created = repo.Add(application);
        return TypedResults.Created($"/api/applications/{created.Id}", created);
    }

    private static Results<Ok<JobApplication>, NotFound> Update(int id, JobApplication application, IJobApplicationRepository repo)
    {
        // The id in the URL wins over any id in the body.
        application.Id = id;
        return repo.Update(application) ? TypedResults.Ok(application) : TypedResults.NotFound();
    }

    private static Results<NoContent, NotFound> Delete(int id, IJobApplicationRepository repo) =>
        repo.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static Ok<ApplicationStats> GetStats(IJobApplicationRepository repo, StatsService statsService)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return TypedResults.Ok(statsService.Build(repo.GetAll(), today));
    }
}
