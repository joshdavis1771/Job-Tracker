using JobTracker.Core;

// Depend on the interface, not the concrete class. Swapping storage later means changing only this line.
IJobApplicationRepository repo = new InMemoryJobApplicationRepository();

// The repository assigns each Id, so we don't set it ourselves.
await repo.AddAsync(new JobApplication
{
    Company = "Xero",
    Role = "Graduate Software Engineer",
    Location = "Wellington",
    DateApplied = new DateOnly(2026, 11, 20),
    Status = ApplicationStatus.Interviewing,
    SalaryMin = 65000m,
    SalaryMax = 75000m,
});

await repo.AddAsync(new JobApplication
{
    Company = "Trade Me",
    Role = "Junior .NET Developer",
    Location = "Auckland",
    DateApplied = new DateOnly(2026, 12, 2),
    Status = ApplicationStatus.Applied,
    Notes = "Referred by a friend"
});

await repo.AddAsync(new JobApplication
{
    Company = "Fisher & Paykel",
    Role = "Software Developer",
    Location = "Auckland",
    DateApplied = new DateOnly(2026, 10, 15),
    Status = ApplicationStatus.Ghosted
});

var today = DateOnly.FromDateTime(DateTime.Today);

// Add
var spark = await repo.AddAsync(new JobApplication
{
    Company = "Spark",
    Role = "Associate Developer",
    Location = "Auckland",
    DateApplied = new DateOnly(2026, 12, 10),
    Status = ApplicationStatus.Rejected
});
Console.WriteLine($"Added Spark with Id {spark.Id}. Total applications: {(await repo.GetAllAsync()).Count}");

// Find
JobApplication? found = await repo.GetByIdAsync(2);
Console.WriteLine(found is not null ? $"Found #2: {found.Company}" : "#2 not found");

// Update
if (found is not null)
{
    found.Status = ApplicationStatus.Interviewing;
    await repo.UpdateAsync(found);
    Console.WriteLine($"Updated #2 to {found.Status.ToLabel()}");
}

// Remove
await repo.DeleteAsync(spark.Id);
Console.WriteLine($"Removed Spark. Total applications: {(await repo.GetAllAsync()).Count}");
Console.WriteLine();

var applications = await repo.GetAllAsync();

foreach (var app in applications)
{
    Console.WriteLine($"#{app.Id} {app.Role} at {app.Company} | {app.Status.ToLabel()} | {app.DaysSinceApplied(today)} days ago");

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

// Stats built with LINQ in StatsService
var stats = new StatsService().Build(applications, today);

Console.WriteLine();
Console.WriteLine("Stats:");
Console.WriteLine($"  Total: {stats.Total}");
Console.WriteLine($"  Active: {stats.Active}");
Console.WriteLine($"  Response rate: {stats.ResponseRate:P0}");
Console.WriteLine($"  Top companies: {string.Join(", ", stats.TopCompanies.Select(c => $"{c.Company} ({c.Applications})"))}");
Console.WriteLine($"  Waiting over {StatsService.WaitingThresholdDays} days: {stats.WaitingOverTwoWeeks.Count}");
