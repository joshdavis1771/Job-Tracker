using JobTracker.Core;

namespace JobTracker.Tests;

public class InMemoryJobApplicationRepositoryTests
{
    // xUnit creates a new instance of this class for every test,
    // so each test gets a fresh, empty repository.
    private readonly InMemoryJobApplicationRepository _repo = new();

    private static JobApplication NewApplication(string company = "Xero") => new()
    {
        Company = company,
        Role = "Graduate Developer",
        Location = "Wellington",
        DateApplied = new DateOnly(2026, 12, 1)
    };

    [Fact]
    public void Add_GivesTheApplicationAnId()
    {
        // Arrange
        var app = NewApplication();

        // Act
        var added = _repo.Add(app);

        // Assert
        Assert.Equal(1, added.Id);
        Assert.Single(_repo.GetAll());
    }

    [Fact]
    public void Add_GivesEachApplicationAUniqueId()
    {
        var first = _repo.Add(NewApplication("Xero"));
        var second = _repo.Add(NewApplication("Trade Me"));

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void GetById_ReturnsTheMatchingApplication()
    {
        var added = _repo.Add(NewApplication("Xero"));

        var found = _repo.GetById(added.Id);

        Assert.NotNull(found);
        Assert.Equal("Xero", found.Company);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenIdDoesNotExist()
    {
        var found = _repo.GetById(999);

        Assert.Null(found);
    }

    [Fact]
    public void Update_ChangesTheStoredApplication()
    {
        var added = _repo.Add(NewApplication());
        var changed = NewApplication();
        changed.Id = added.Id;
        changed.Status = ApplicationStatus.Offer;

        bool updated = _repo.Update(changed);

        Assert.True(updated);
        Assert.Equal(ApplicationStatus.Offer, _repo.GetById(added.Id)!.Status);
    }

    [Fact]
    public void Update_ReturnsFalse_WhenIdDoesNotExist()
    {
        var app = NewApplication();
        app.Id = 999;

        bool updated = _repo.Update(app);

        Assert.False(updated);
    }

    [Fact]
    public void Delete_RemovesTheApplication()
    {
        var added = _repo.Add(NewApplication());

        bool deleted = _repo.Delete(added.Id);

        Assert.True(deleted);
        Assert.Empty(_repo.GetAll());
        Assert.Null(_repo.GetById(added.Id));
    }

    [Fact]
    public void Delete_ReturnsFalse_WhenIdDoesNotExist()
    {
        bool deleted = _repo.Delete(999);

        Assert.False(deleted);
    }
}
