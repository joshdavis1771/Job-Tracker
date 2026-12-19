namespace JobTracker.Core;

public class InMemoryJobApplicationRepository : IJobApplicationRepository
{
    private readonly List<JobApplication> _applications = [];
    private readonly Lock _lock = new();
    private int _nextId = 1;

    // Nothing here actually waits on I/O, so each method finishes immediately and
    // wraps its result in a completed Task (like Promise.resolve(value) in JS).

    public Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            // Return a copy so callers can't change the internal list behind our back.
            IReadOnlyList<JobApplication> copy = _applications.ToList();
            return Task.FromResult(copy);
        }
    }

    public Task<JobApplication?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_applications.Find(a => a.Id == id));
        }
    }

    public Task<JobApplication> AddAsync(JobApplication app, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            app.Id = _nextId++;
            _applications.Add(app);
            return Task.FromResult(app);
        }
    }

    public Task UpdateAsync(JobApplication app, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            int index = _applications.FindIndex(a => a.Id == app.Id);
            if (index == -1)
            {
                throw new ApplicationNotFoundException(app.Id);
            }

            _applications[index] = app;
            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (_applications.RemoveAll(a => a.Id == id) == 0)
            {
                throw new ApplicationNotFoundException(id);
            }

            return Task.CompletedTask;
        }
    }
}
