namespace JobTracker.Core;

public static class ApplicationStatusExtensions
{
    // An extension method: lets you write status.ToLabel() as if it were built into the enum.
    public static string ToLabel(this ApplicationStatus status) => status switch
    {
        ApplicationStatus.Applied => "Applied 📨",
        ApplicationStatus.Interviewing => "Interviewing 🗣️",
        ApplicationStatus.Offer => "Offer 🎉",
        ApplicationStatus.Rejected => "Rejected ❌",
        ApplicationStatus.Ghosted => "Ghosted 👻",
        _ => "Unknown"
    };
}
