using JobTracker.Core;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Data;

// Same contract as InMemoryJobApplicationRepository, backed by SQLite instead of a List.
// The DbContext arrives through the constructor (dependency injection).
public class EfJobApplicationRepository(JobTrackerDbContext db) : IJobApplicationRepository
{
    public IReadOnlyList<JobApplication> GetAll() =>
        // AsNoTracking: read-only query, so EF doesn't need to watch these objects for changes.
        db.Applications.AsNoTracking().OrderBy(a => a.Id).ToList();

    public JobApplication? GetById(int id) => db.Applications.Find(id);

    public JobApplication Add(JobApplication app)
    {
        app.Id = 0; // let the database generate the Id
        db.Applications.Add(app);
        db.SaveChanges();
        return app;
    }

    public bool Update(JobApplication app)
    {
        var existing = db.Applications.Find(app.Id);
        if (existing is null)
        {
            return false;
        }

        // Copy every property value from app onto the tracked entity, then save.
        db.Entry(existing).CurrentValues.SetValues(app);
        db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var existing = db.Applications.Find(id);
        if (existing is null)
        {
            return false;
        }

        db.Applications.Remove(existing);
        db.SaveChanges();
        return true;
    }
}
