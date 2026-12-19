using JobTracker.Core;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Data;

// The DbContext is EF Core's "session" with the database. Each DbSet is a table.
public class JobTrackerDbContext(DbContextOptions<JobTrackerDbContext> options) : DbContext(options)
{
    public DbSet<JobApplication> Applications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var application = modelBuilder.Entity<JobApplication>();

        application.Property(a => a.Company).HasMaxLength(200).IsRequired();
        application.Property(a => a.Role).HasMaxLength(200).IsRequired();
        application.Property(a => a.Location).HasMaxLength(200);
        application.Property(a => a.Notes).HasMaxLength(2000);

        // Store the enum as text ("Interviewing") rather than a number, so the database is readable.
        application.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

        // Seed data: inserted by the migration, so the API isn't empty on first run.
        application.HasData(
            new JobApplication
            {
                Id = 1,
                Company = "Xero",
                Role = "Graduate Software Engineer",
                Location = "Wellington",
                DateApplied = new DateOnly(2026, 11, 20),
                Status = ApplicationStatus.Interviewing,
                SalaryMin = 65000m,
                SalaryMax = 75000m
            },
            new JobApplication
            {
                Id = 2,
                Company = "Trade Me",
                Role = "Junior .NET Developer",
                Location = "Auckland",
                DateApplied = new DateOnly(2026, 12, 2),
                Status = ApplicationStatus.Applied,
                Notes = "Referred by a friend"
            },
            new JobApplication
            {
                Id = 3,
                Company = "Fisher & Paykel",
                Role = "Software Developer",
                Location = "Auckland",
                DateApplied = new DateOnly(2026, 10, 15),
                Status = ApplicationStatus.Ghosted
            });
    }
}
