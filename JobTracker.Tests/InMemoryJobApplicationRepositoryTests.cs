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

    // xUnit tests can be async: return Task and await inside, just like an async Vitest test.

    [Fact]
    public async Task AddAsync_GivesTheApplicationAnId()
    {
        // Arrange
        var app = NewApplication();

        // Act
        var added = await _repo.AddAsync(app);

        // Assert
        Assert.Equal(1, added.Id);
        Assert.Single(await _repo.GetAllAsync());
    }

    [Fact]
    public async Task AddAsync_GivesEachApplicationAUniqueId()
    {
        var first = await _repo.AddAsync(NewApplication("Xero"));
        var second = await _repo.AddAsync(NewApplication("Trade Me"));

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsTheMatchingApplication()
    {
        var added = await _repo.AddAsync(NewApplication("Xero"));

        var found = await _repo.GetByIdAsync(added.Id);

        Assert.NotNull(found);
        Assert.Equal("Xero", found.Company);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenIdDoesNotExist()
    {
        var found = await _repo.GetByIdAsync(999);

        Assert.Null(found);
    }

    [Fact]
    public async Task UpdateAsync_ChangesTheStoredApplication()
    {
        var added = await _repo.AddAsync(NewApplication());
        var changed = NewApplication();
        changed.Id = added.Id;
        changed.Status = ApplicationStatus.Offer;

        await _repo.UpdateAsync(changed);

        Assert.Equal(ApplicationStatus.Offer, (await _repo.GetByIdAsync(added.Id))!.Status);
    }

    [Fact]
    public async Task UpdateAsync_Throws_WhenIdDoesNotExist()
    {
        var app = NewApplication();
        app.Id = 999;

        // Act + Assert: ThrowsAsync checks the right exception type is thrown
        var ex = await Assert.ThrowsAsync<ApplicationNotFoundException>(() => _repo.UpdateAsync(app));

        Assert.Equal(999, ex.ApplicationId);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheApplication()
    {
        var added = await _repo.AddAsync(NewApplication());

        await _repo.DeleteAsync(added.Id);

        Assert.Empty(await _repo.GetAllAsync());
        Assert.Null(await _repo.GetByIdAsync(added.Id));
    }

    [Fact]
    public async Task DeleteAsync_Throws_WhenIdDoesNotExist()
    {
        var ex = await Assert.ThrowsAsync<ApplicationNotFoundException>(() => _repo.DeleteAsync(999));

        Assert.Equal(999, ex.ApplicationId);
    }
}
