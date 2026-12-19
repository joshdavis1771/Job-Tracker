using JobTracker.Core;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Data;

// Same contract as InMemoryJobApplicationRepository, backed by SQLite instead of a List.
// The DbContext arrives through the constructor (dependency injection).
public class EfJobApplicationRepository(JobTrackerDbContext db) : IJobApplicationRepository
{
    public async Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default) =>
        // AsNoTracking: read-only query, so EF doesn't need to watch these objects for changes.
        await db.Applications.AsNoTracking().OrderBy(a => a.Id).ToListAsync(cancellationToken);

    public async Task<JobApplication?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Applications.FindAsync([id], cancellationToken);

    public async Task<JobApplication> AddAsync(JobApplication app, CancellationToken cancellationToken = default)
    {
        app.Id = 0; // let the database generate the Id
        db.Applications.Add(app);
        await db.SaveChangesAsync(cancellationToken);
        return app;
    }

    public async Task<bool> UpdateAsync(JobApplication app, CancellationToken cancellationToken = default)
    {
        var existing = await db.Applications.FindAsync([app.Id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        // Copy every property value from app onto the tracked entity, then save.
        db.Entry(existing).CurrentValues.SetValues(app);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await db.Applications.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        db.Applications.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
