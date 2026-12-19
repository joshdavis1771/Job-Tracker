# Job Tracker API

A REST API for tracking job applications, with stats such as response rate and which applications are still waiting on a reply. I built it to learn C# and .NET after working in JavaScript/TypeScript, and to keep track of my own job hunt.

![Interactive API docs (Scalar)](docs/api-docs.png)

## Tech stack

- **C# / .NET 10**
- **ASP.NET Core** minimal APIs, with OpenAPI and [Scalar](https://scalar.com) for interactive docs
- **Entity Framework Core** with **SQLite**, using migrations and seed data
- **xUnit** for unit tests

## Features

- Create, read, update and delete job applications (company, role, location, date applied, status, salary range, notes)
- A `/api/stats` endpoint built with LINQ: totals, active applications, response rate, counts by status, top companies and applications waiting more than two weeks
- Request validation with clear `400` responses that list every problem at once
- Consistent [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) error responses, with global exception handling and no stack traces leaked
- Data access is fully async, behind a repository interface (`IJobApplicationRepository`), with an in-memory version and an EF Core version
- CORS set up for a React/Vite front end on `localhost:5173`

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
git clone https://github.com/joshdavis1771/Job-Tracker.git
cd Job-Tracker
dotnet run --project JobTracker.Api
```

Open **http://localhost:5009** to go straight to the interactive docs. From there you can try every endpoint in the browser.

On first run, the SQLite database (`JobTracker.Api/jobtracker.db`) is created automatically and seeded with three sample applications. Delete the file to start fresh.

You can also send requests from VS Code or Rider with [`JobTracker.Api/JobTracker.Api.http`](JobTracker.Api/JobTracker.Api.http).

## Run the tests

```sh
dotnet test
```

43 unit tests cover the model logic, status labels, the in-memory repository, the stats calculations (including the empty list case) and request validation.

## Endpoints

| Method | Route | Description | Responses |
| ------ | ----- | ----------- | --------- |
| `GET` | `/api/applications` | List all applications | `200` |
| `GET` | `/api/applications/{id}` | Get one application | `200`, `404` |
| `POST` | `/api/applications` | Create an application | `201`, `400` |
| `PUT` | `/api/applications/{id}` | Replace an application | `200`, `400`, `404` |
| `DELETE` | `/api/applications/{id}` | Delete an application | `204`, `404` |
| `GET` | `/api/stats` | Summary stats | `200` |

The OpenAPI document is at `/openapi/v1.json`, and the docs UI is at `/scalar`.

Example request body for `POST` and `PUT`:

```json
{
  "company": "Xero",
  "role": "Graduate Software Engineer",
  "location": "Wellington",
  "dateApplied": "2026-11-20",
  "status": "Interviewing",
  "salaryMin": 65000,
  "salaryMax": 75000,
  "notes": "Second interview booked"
}
```

`status` is one of `Applied` (the default), `Interviewing`, `Offer`, `Rejected` or `Ghosted`.

Validation rules:
- `company` and `role` are required
- `dateApplied` is required and can't be in the future
- `salaryMin` can't be more than `salaryMax`

## Project structure

```
JobTracker.slnx
├── JobTracker.Core/      Models, enums, request DTOs, validation, StatsService, repository interface (no web or database code)
├── JobTracker.Api/       ASP.NET Core minimal API, EF Core DbContext and repository, migrations, error handling
├── JobTracker.Tests/     xUnit tests for Core
└── JobTracker.Console/   A console app I used to try out C# basics before building the API
```

The endpoints depend only on `IJobApplicationRepository`. Moving from an in-memory list to SQLite meant changing one line of dependency-injection setup, and the endpoints themselves stayed the same.

## Database migrations

The `dotnet-ef` tool is pinned in `dotnet-tools.json`:

```sh
dotnet tool restore
dotnet ef migrations add <Name> --project JobTracker.Api
dotnet ef database update --project JobTracker.Api
```

## What I'd do next

- Integration tests that call the real endpoints with `WebApplicationFactory`
- Filtering and sorting with query strings, e.g. `GET /api/applications?status=Interviewing&sort=dateApplied`
- An `Interview` model (date, type, notes) linked to each application, plus an "upcoming interviews" endpoint
- A GitHub Actions workflow that builds and tests on every push
- A Dockerfile and deployment to Render or Azure App Service
- Swapping SQLite for PostgreSQL
- A small React front end with a list, an add form and a stats panel

---

This project followed a step-by-step .NET fundamentals challenge. The original brief is in [docs/CHALLENGE.md](docs/CHALLENGE.md).
