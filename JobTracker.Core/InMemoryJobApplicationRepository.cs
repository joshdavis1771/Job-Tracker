namespace JobTracker.Core;

public class InMemoryJobApplicationRepository : IJobApplicationRepository
{
    private readonly List<JobApplication> _applications = [];
    private readonly Lock _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<JobApplication> GetAll()
    {
        lock (_lock)
        {
            // Return a copy so callers can't change the internal list behind our back.
            return _applications.ToList();
        }
    }

    public JobApplication? GetById(int id)
    {
        lock (_lock)
        {
            return _applications.Find(a => a.Id == id);
        }
    }

    public JobApplication Add(JobApplication app)
    {
        lock (_lock)
        {
            app.Id = _nextId++;
            _applications.Add(app);
            return app;
        }
    }

    public bool Update(JobApplication app)
    {
        lock (_lock)
        {
            int index = _applications.FindIndex(a => a.Id == app.Id);
            if (index == -1)
            {
                return false;
            }

            _applications[index] = app;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _applications.RemoveAll(a => a.Id == id) > 0;
        }
    }
}
