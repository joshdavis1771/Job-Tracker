using JobTracker.Core;

namespace JobTracker.Tests;

public class JobApplicationTests
{
    private static readonly DateOnly Today = new(2026, 12, 19);

    [Fact]
    public void DaysSinceApplied_ReturnsDaysBetweenDateAppliedAndToday()
    {
        // Arrange
        var app = new JobApplication { DateApplied = new DateOnly(2026, 12, 9) };

        // Act
        int days = app.DaysSinceApplied(Today);

        // Assert
        Assert.Equal(10, days);
    }

    [Fact]
    public void NeedsFollowUp_IsTrue_WhenStillAppliedAfterTenDays()
    {
        var app = new JobApplication
        {
            Status = ApplicationStatus.Applied,
            DateApplied = Today.AddDays(-11)
        };

        bool result = app.NeedsFollowUp(Today);

        Assert.True(result);
    }

    [Fact]
    public void NeedsFollowUp_IsFalse_WhenAppliedRecently()
    {
        var app = new JobApplication
        {
            Status = ApplicationStatus.Applied,
            DateApplied = Today.AddDays(-3)
        };

        bool result = app.NeedsFollowUp(Today);

        Assert.False(result);
    }

    [Fact]
    public void NeedsFollowUp_IsFalse_WhenNoLongerInAppliedStatus()
    {
        var app = new JobApplication
        {
            Status = ApplicationStatus.Interviewing,
            DateApplied = Today.AddDays(-30)
        };

        bool result = app.NeedsFollowUp(Today);

        Assert.False(result);
    }

    [Fact]
    public void NeedsFollowUp_UsesCustomThreshold()
    {
        var app = new JobApplication
        {
            Status = ApplicationStatus.Applied,
            DateApplied = Today.AddDays(-6)
        };

        bool result = app.NeedsFollowUp(Today, followUpAfterDays: 5);

        Assert.True(result);
    }

    [Theory]
    [InlineData(ApplicationStatus.Applied, true)]
    [InlineData(ApplicationStatus.Interviewing, true)]
    [InlineData(ApplicationStatus.Offer, false)]
    [InlineData(ApplicationStatus.Rejected, false)]
    [InlineData(ApplicationStatus.Ghosted, false)]
    public void IsActive_OnlyForAppliedAndInterviewing(ApplicationStatus status, bool expected)
    {
        var app = new JobApplication { Status = status };

        Assert.Equal(expected, app.IsActive());
    }
}
