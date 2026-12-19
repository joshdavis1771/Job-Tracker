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

// A List can grow and shrink, unlike an array. Every item must be a JobApplication.
List<JobApplication> applications = [app1, app2, app3];
var today = DateOnly.FromDateTime(DateTime.Today);

// Add
applications.Add(new JobApplication
{
    Id = 4,
    Company = "Spark",
    Role = "Associate Developer",
    Location = "Auckland",
    DateApplied = new DateOnly(2026, 12, 10),
    Status = ApplicationStatus.Rejected
});
Console.WriteLine($"Added Spark. Total applications: {applications.Count}");

// Find (returns null if nothing matches, hence the nullable type)
JobApplication? found = applications.Find(a => a.Id == 2);
Console.WriteLine(found is not null ? $"Found #2: {found.Company}" : "#2 not found");

// Remove
var spark = applications.Find(a => a.Company == "Spark");
if (spark is not null)
{
    applications.Remove(spark);
}
Console.WriteLine($"Removed Spark. Total applications: {applications.Count}");
Console.WriteLine();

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

// Count applications per status with a Dictionary (like a JS object used as a map)
var countsByStatus = new Dictionary<ApplicationStatus, int>();
foreach (var app in applications)
{
    // TryGetValue returns false instead of throwing when the key isn't there yet.
    if (countsByStatus.TryGetValue(app.Status, out int current))
    {
        countsByStatus[app.Status] = current + 1;
    }
    else
    {
        countsByStatus[app.Status] = 1;
    }
}

Console.WriteLine();
Console.WriteLine("Applications by status:");
foreach (var status in Enum.GetValues<ApplicationStatus>())
{
    int count = countsByStatus.TryGetValue(status, out int n) ? n : 0;
    Console.WriteLine($"  {status.ToLabel()}: {count}");
}
