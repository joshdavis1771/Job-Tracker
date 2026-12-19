namespace JobTracker.Core;

// A custom exception type, so callers can catch "not found" separately from other errors.
public class ApplicationNotFoundException(int id)
    : Exception($"Job application {id} was not found.")
{
    public int ApplicationId { get; } = id;
}
