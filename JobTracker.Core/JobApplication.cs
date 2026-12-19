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

    // "today" is passed in rather than read from the clock, so tests can pick any date.
    public int DaysSinceApplied(DateOnly today) => today.DayNumber - DateApplied.DayNumber;

    public bool IsActive() => Status is ApplicationStatus.Applied or ApplicationStatus.Interviewing;

    public bool NeedsFollowUp(DateOnly today, int followUpAfterDays = 10)
    {
        return Status == ApplicationStatus.Applied && DaysSinceApplied(today) > followUpAfterDays;
    }
}
