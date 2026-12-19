namespace JobTracker.Core;

public static class ApplicationRequestValidator
{
    // Returns field name -> error messages, the shape Results.ValidationProblem expects.
    // An empty dictionary means the request is valid.
    public static Dictionary<string, string[]> Validate(IApplicationRequest request, DateOnly today)
    {
        var errors = new Dictionary<string, List<string>>();

        void AddError(string field, string message)
        {
            if (!errors.TryGetValue(field, out var list))
            {
                list = [];
                errors[field] = list;
            }
            list.Add(message);
        }

        // JSON can still send null for a non-nullable string, so check for it.
        if (string.IsNullOrWhiteSpace(request.Company))
        {
            AddError("company", "Company is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Role))
        {
            AddError("role", "Role is required.");
        }

        if (request.DateApplied == default)
        {
            AddError("dateApplied", "DateApplied is required.");
        }
        else if (request.DateApplied > today)
        {
            AddError("dateApplied", "DateApplied can't be in the future.");
        }

        if (!Enum.IsDefined(request.Status))
        {
            AddError("status", $"Status must be one of: {string.Join(", ", Enum.GetNames<ApplicationStatus>())}.");
        }

        if (request.SalaryMin < 0)
        {
            AddError("salaryMin", "SalaryMin can't be negative.");
        }

        if (request.SalaryMin is not null && request.SalaryMax is not null && request.SalaryMin > request.SalaryMax)
        {
            AddError("salaryMin", "SalaryMin can't be more than SalaryMax.");
        }

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }
}
