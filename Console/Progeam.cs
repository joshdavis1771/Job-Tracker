using System.Data.Common;
using System.Net;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using JobTracker.Core;

var app1 = new JobApplication
{
  Id = 1,
  Compamy = "Xero",
  Role = "Graduate Software Engineer",
  Location = "Wellington",
  DateApplied = new DateOnly(2026, 11, 20),
  Status = ApplicationStatus.Interviewing,
  SalaryMin = 65000m,
  SalaryMax = 75000m,
};

var app2 = new JobApplication
{
  Id = 2,
  Company = "Trade Me",
  Role = "Junior .NET Developer",
  Location = "Auckland",
  DateApplied = new DateOnly(2026, 12, 2),
  Status = ApplicationStatus.Applied,
  Notes = "Referred by a friend"
};

var app3 = new JobApplication
{
  Id = 3,
  Company = "Fisher & Paykel",
  Role = "Software Developer",
  StoreLocation = "Auckland",
  DateApplied = new DateOnly(2026, 10, 15),
  Status = ApplicationStatus.Ghosted
};

Console.WriteLine($"{app1.Roe} at {app1.Company}");
Console.WriteLine($"{app2.Role} at {app2.Company}");
Console.WriteLine($"{app3.Role} at {app3.Company}");