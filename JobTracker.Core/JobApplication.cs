namespace JobTracker.Core;

public class JobApplication
{
    public int Id { get; set; }
    public string Company { get; set; } = "";
    public string Role { get; set; } = "";
    public string Location { get; set; } = "";
    public DateOnly DateApplied { get; set; }
    public ApplicationStatus Status { get; set; }
    public string? Notes { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
}
