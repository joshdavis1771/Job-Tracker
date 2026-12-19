using JobTracker.Core;

namespace JobTracker.Tests;

public class ApplicationStatusLabelTests
{
    [Theory]
    [InlineData(ApplicationStatus.Applied, "Applied 📨")]
    [InlineData(ApplicationStatus.Interviewing, "Interviewing 🗣️")]
    [InlineData(ApplicationStatus.Offer, "Offer 🎉")]
    [InlineData(ApplicationStatus.Rejected, "Rejected ❌")]
    [InlineData(ApplicationStatus.Ghosted, "Ghosted 👻")]
    public void ToLabel_ReturnsFriendlyLabel(ApplicationStatus status, string expected)
    {
        // Act
        string label = status.ToLabel();

        // Assert
        Assert.Equal(expected, label);
    }

    [Fact]
    public void ToLabel_ReturnsUnknown_ForUndefinedValue()
    {
        var status = (ApplicationStatus)99;

        Assert.Equal("Unknown", status.ToLabel());
    }
}
