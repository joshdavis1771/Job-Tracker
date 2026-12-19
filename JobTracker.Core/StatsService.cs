namespace JobTracker.Core;

public class StatsService
{
    public const int WaitingThresholdDays = 14;

    public ApplicationStats Build(IEnumerable<JobApplication> applications, DateOnly today, int topCompanyCount = 3)
    {
        // Materialise once so we don't re-enumerate the source for every query below.
        var apps = applications.ToList();

        int total = apps.Count;
        int active = apps.Count(a => a.IsActive());

        // "Responded" means it moved past Applied to anything except Ghosted.
        int responded = apps.Count(a => a.Status is not (ApplicationStatus.Applied or ApplicationStatus.Ghosted));
        double responseRate = total == 0 ? 0 : (double)responded / total;

        var byStatus = apps
            .GroupBy(a => a.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        var topCompanies = apps
            .GroupBy(a => a.Company, StringComparer.OrdinalIgnoreCase)
            .Select(g => new CompanyCount(g.First().Company, g.Count()))
            .OrderByDescending(c => c.Applications)
            .ThenBy(c => c.Company)
            .Take(topCompanyCount)
            .ToList();

        var waiting = apps
            .Where(a => a.Status == ApplicationStatus.Applied && a.DaysSinceApplied(today) > WaitingThresholdDays)
            .Select(a => new WaitingApplication(a.Id, a.Company, a.Role, a.DaysSinceApplied(today)))
            .OrderByDescending(w => w.DaysWaiting)
            .ToList();

        return new ApplicationStats(total, active, responseRate, byStatus, topCompanies, waiting);
    }
}
