using JobTracker.Core;

var app1 = new JobApplication
{
    Id = 1,
    Company = "Xero",
    Role = "Graduate Software Engineer",
    Location = "Wellington",
    DateApplied = new DateOnly(2026, 11, 20),
    Status = ApplicationStatus.Interviewing,
    SalaryMin = 65000m,
    SalaryMax = 75000m,
};

var app2 = new JobApplication
{
    Id = 2,
    Company = "Trade Me",
    Role = "Junior .NET Developer",
    Location = "Auckland",
    DateApplied = new DateOnly(2026, 12, 2),
    Status = ApplicationStatus.Applied,
    Notes = "Referred by a friend"
};

var app3 = new JobApplication
{
    Id = 3,
    Company = "Fisher & Paykel",
    Role = "Software Developer",
    Location = "Auckland",
    DateApplied = new DateOnly(2026, 10, 15),
    Status = ApplicationStatus.Ghosted
};

JobApplication[] applications = [app1, app2, app3];
var today = DateOnly.FromDateTime(DateTime.Today);

foreach (var app in applications)
{
    Console.WriteLine($"{app.Role} at {app.Company} | {app.Status.ToLabel()} | {app.DaysSinceApplied(today)} days ago");

    if (app.NeedsFollowUp(today))
    {
        Console.WriteLine("   ⏰ Follow up!");
    }
    else
    {
        Console.WriteLine("   No action needed");
    }
}
