using JobTracker.Core;

namespace JobTracker.Tests;

public class ApplicationRequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 19);

    private static CreateApplicationRequest ValidRequest() => new(
        Company: "Xero",
        Role: "Graduate Software Engineer",
        Location: "Wellington",
        DateApplied: new DateOnly(2026, 12, 1),
        SalaryMin: 60000m,
        SalaryMax: 70000m);

    [Fact]
    public void Validate_ReturnsNoErrors_ForAValidRequest()
    {
        var errors = ApplicationRequestValidator.Validate(ValidRequest(), Today);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_RequiresCompany(string? company)
    {
        // "with" copies a record and changes just the listed properties
        var request = ValidRequest() with { Company = company! };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Contains("company", errors.Keys);
    }

    [Fact]
    public void Validate_RequiresRole()
    {
        var request = ValidRequest() with { Role = "" };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Contains("role", errors.Keys);
    }

    [Fact]
    public void Validate_RejectsSalaryMinAboveSalaryMax()
    {
        var request = ValidRequest() with { SalaryMin = 90000m, SalaryMax = 70000m };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Equal(["SalaryMin can't be more than SalaryMax."], errors["salaryMin"]);
    }

    [Fact]
    public void Validate_AllowsOnlyOneSalaryBound()
    {
        var request = ValidRequest() with { SalaryMin = 90000m, SalaryMax = null };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_RejectsFutureDateApplied()
    {
        var request = ValidRequest() with { DateApplied = Today.AddDays(1) };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Contains("dateApplied", errors.Keys);
    }

    [Fact]
    public void Validate_AllowsTodayAsDateApplied()
    {
        var request = ValidRequest() with { DateApplied = Today };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_RequiresDateApplied()
    {
        var request = ValidRequest() with { DateApplied = default };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Contains("dateApplied", errors.Keys);
    }

    [Fact]
    public void Validate_RejectsUndefinedStatus()
    {
        var request = ValidRequest() with { Status = (ApplicationStatus)99 };

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Contains("status", errors.Keys);
    }

    [Fact]
    public void Validate_ReportsEveryProblemAtOnce()
    {
        var request = new CreateApplicationRequest("", "", null, Today.AddDays(5), SalaryMin: 2, SalaryMax: 1);

        var errors = ApplicationRequestValidator.Validate(request, Today);

        Assert.Equal(["company", "dateApplied", "role", "salaryMin"], errors.Keys.Order());
    }

    [Fact]
    public void ToJobApplication_TrimsAndMapsFields()
    {
        var request = ValidRequest() with { Company = "  Xero  ", Notes = "   " };

        var app = request.ToJobApplication(id: 7);

        Assert.Equal(7, app.Id);
        Assert.Equal("Xero", app.Company);
        Assert.Null(app.Notes);
        Assert.Equal(ApplicationStatus.Applied, app.Status);
    }
}
