namespace JobTracker.Core;

// A contract for storing applications. Code that depends on this interface
// doesn't care whether the data lives in a List or a database.
// Task<T> is .NET's Promise<T>. The CancellationToken lets ASP.NET Core
// stop the work if the client disconnects mid-request.
public interface IJobApplicationRepository
{
    Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<JobApplication?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<JobApplication> AddAsync(JobApplication app, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(JobApplication app, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
