using JobTracker.Core;

namespace JobTracker.Tests;

public class StatsServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 19);
    private readonly StatsService _service = new();

    private static JobApplication App(int id, string company, ApplicationStatus status, int daysAgo) => new()
    {
        Id = id,
        Company = company,
        Role = "Developer",
        Status = status,
        DateApplied = Today.AddDays(-daysAgo)
    };

    [Fact]
    public void Build_WithEmptyList_ReturnsZerosWithoutDividingByZero()
    {
        // Act
        var stats = _service.Build([], Today);

        // Assert
        Assert.Equal(0, stats.Total);
        Assert.Equal(0, stats.Active);
        Assert.Equal(0, stats.ResponseRate);
        Assert.Empty(stats.ByStatus);
        Assert.Empty(stats.TopCompanies);
        Assert.Empty(stats.WaitingOverTwoWeeks);
    }

    [Fact]
    public void Build_CountsTotalAndActive()
    {
        List<JobApplication> apps =
        [
            App(1, "Xero", ApplicationStatus.Applied, 1),
            App(2, "Trade Me", ApplicationStatus.Interviewing, 1),
            App(3, "Spark", ApplicationStatus.Rejected, 1),
        ];

        var stats = _service.Build(apps, Today);

        Assert.Equal(3, stats.Total);
        Assert.Equal(2, stats.Active);
    }

    [Fact]
    public void Build_ResponseRate_ExcludesAppliedAndGhosted()
    {
        // Arrange: 2 of 4 got a response (Interviewing, Rejected)
        List<JobApplication> apps =
        [
            App(1, "A", ApplicationStatus.Applied, 1),
            App(2, "B", ApplicationStatus.Ghosted, 1),
            App(3, "C", ApplicationStatus.Interviewing, 1),
            App(4, "D", ApplicationStatus.Rejected, 1),
        ];

        // Act
        var stats = _service.Build(apps, Today);

        // Assert
        Assert.Equal(0.5, stats.ResponseRate, precision: 5);
    }

    [Fact]
    public void Build_CountsByStatus()
    {
        List<JobApplication> apps =
        [
            App(1, "A", ApplicationStatus.Applied, 1),
            App(2, "B", ApplicationStatus.Applied, 1),
            App(3, "C", ApplicationStatus.Offer, 1),
        ];

        var stats = _service.Build(apps, Today);

        Assert.Equal(2, stats.ByStatus[ApplicationStatus.Applied]);
        Assert.Equal(1, stats.ByStatus[ApplicationStatus.Offer]);
        Assert.False(stats.ByStatus.ContainsKey(ApplicationStatus.Ghosted));
    }

    [Fact]
    public void Build_TopCompanies_OrderedByApplicationCount_IgnoringCase()
    {
        List<JobApplication> apps =
        [
            App(1, "Xero", ApplicationStatus.Applied, 1),
            App(2, "xero", ApplicationStatus.Rejected, 1),
            App(3, "Xero", ApplicationStatus.Applied, 1),
            App(4, "Spark", ApplicationStatus.Applied, 1),
            App(5, "Spark", ApplicationStatus.Applied, 1),
            App(6, "Trade Me", ApplicationStatus.Applied, 1),
            App(7, "Atlassian", ApplicationStatus.Applied, 1),
        ];

        var stats = _service.Build(apps, Today, topCompanyCount: 3);

        Assert.Equal(3, stats.TopCompanies.Count);
        Assert.Equal(new CompanyCount("Xero", 3), stats.TopCompanies[0]);
        Assert.Equal(new CompanyCount("Spark", 2), stats.TopCompanies[1]);
        // Ties are broken alphabetically: Atlassian before Trade Me
        Assert.Equal(new CompanyCount("Atlassian", 1), stats.TopCompanies[2]);
    }

    [Fact]
    public void Build_WaitingOverTwoWeeks_OnlyIncludesAppliedOlderThan14Days()
    {
        List<JobApplication> apps =
        [
            App(1, "Old applied", ApplicationStatus.Applied, 20),
            App(2, "Exactly 14", ApplicationStatus.Applied, 14),
            App(3, "Recent", ApplicationStatus.Applied, 3),
            App(4, "Old interviewing", ApplicationStatus.Interviewing, 30),
            App(5, "Older applied", ApplicationStatus.Applied, 40),
        ];

        var stats = _service.Build(apps, Today);

        Assert.Equal(2, stats.WaitingOverTwoWeeks.Count);
        Assert.Equal(new WaitingApplication(5, "Older applied", "Developer", 40), stats.WaitingOverTwoWeeks[0]);
        Assert.Equal(new WaitingApplication(1, "Old applied", "Developer", 20), stats.WaitingOverTwoWeeks[1]);
    }
}
