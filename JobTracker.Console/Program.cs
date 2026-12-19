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
    int daysSinceApplied = today.DayNumber - app.DateApplied.DayNumber;

    string statusLabel = app.Status switch
    {
        ApplicationStatus.Applied => "Applied 📨",
        ApplicationStatus.Interviewing => "Interviewing 🗣️",
        ApplicationStatus.Offer => "Offer 🎉",
        ApplicationStatus.Rejected => "Rejected ❌",
        ApplicationStatus.Ghosted => "Ghosted 👻",
        _ => "Unknown"
    };

    Console.WriteLine($"{app.Role} at {app.Company} | {statusLabel} | {daysSinceApplied} days ago");

    if (app.Status == ApplicationStatus.Applied && daysSinceApplied > 10)
    {
        Console.WriteLine("   ⏰ Follow up!");
    }
    else
    {
        Console.WriteLine("   No action needed");
    }
}
