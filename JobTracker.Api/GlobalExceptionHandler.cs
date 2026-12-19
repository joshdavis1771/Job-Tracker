using JobTracker.Core;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api;

// One place that turns exceptions into ProblemDetails JSON responses (RFC 9457),
// instead of a try/catch in every endpoint.
public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // C# exceptions have types, so we can match on them like a switch over error kinds.
        var (status, title, detail) = exception switch
        {
            ApplicationNotFoundException notFound =>
                (StatusCodes.Status404NotFound, "Application not found", notFound.Message),

            // Thrown by ASP.NET Core for malformed JSON, wrong types, invalid enum names, etc.
            BadHttpRequestException badRequest =>
                (badRequest.StatusCode, "Bad request", "The request body couldn't be read. Check the JSON and field types."),

            // Anything else is a bug or an outage: log the details, but don't leak them to the client.
            _ => (StatusCodes.Status500InternalServerError, "Something went wrong", "An unexpected error occurred.")
        };

        if (status >= 500)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            }
        });
    }
}
