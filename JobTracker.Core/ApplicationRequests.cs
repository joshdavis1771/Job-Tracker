namespace JobTracker.Core;

// DTOs (data transfer objects): the shape clients are allowed to send.
// There's no Id here, so a client can't choose or overwrite one.

public interface IApplicationRequest
{
    string Company { get; }
    string Role { get; }
    string? Location { get; }
    DateOnly DateApplied { get; }
    ApplicationStatus Status { get; }
    string? Notes { get; }
    decimal? SalaryMin { get; }
    decimal? SalaryMax { get; }
}

public record CreateApplicationRequest(
    string Company,
    string Role,
    string? Location,
    DateOnly DateApplied,
    ApplicationStatus Status = ApplicationStatus.Applied,
    string? Notes = null,
    decimal? SalaryMin = null,
    decimal? SalaryMax = null) : IApplicationRequest;

public record UpdateApplicationRequest(
    string Company,
    string Role,
    string? Location,
    DateOnly DateApplied,
    ApplicationStatus Status,
    string? Notes = null,
    decimal? SalaryMin = null,
    decimal? SalaryMax = null) : IApplicationRequest;

public static class ApplicationRequestExtensions
{
    public static JobApplication ToJobApplication(this IApplicationRequest request, int id = 0) => new()
    {
        Id = id,
        Company = request.Company.Trim(),
        Role = request.Role.Trim(),
        Location = request.Location?.Trim() ?? "",
        DateApplied = request.DateApplied,
        Status = request.Status,
        Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
        SalaryMin = request.SalaryMin,
        SalaryMax = request.SalaryMax
    };
}
