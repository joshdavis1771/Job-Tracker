namespace JobTracker.Core;

// A contract for storing applications. Code that depends on this interface
// doesn't care whether the data lives in a List or a database.
public interface IJobApplicationRepository
{
    IReadOnlyList<JobApplication> GetAll();
    JobApplication? GetById(int id);
    JobApplication Add(JobApplication app);
    bool Update(JobApplication app);
    bool Delete(int id);
}
