namespace JobTracker.Core;

// Records are immutable data types with value equality: a good fit for results like these.
public record ApplicationStats(
    int Total,
    int Active,
    double ResponseRate,
    IReadOnlyDictionary<ApplicationStatus, int> ByStatus,
    IReadOnlyList<CompanyCount> TopCompanies,
    IReadOnlyList<WaitingApplication> WaitingOverTwoWeeks);

public record CompanyCount(string Company, int Applications);

public record WaitingApplication(int Id, string Company, string Role, int DaysWaiting);
