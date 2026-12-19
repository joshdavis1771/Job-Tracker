# Job Tracker API (.NET fundamentals)

Learning objectives:

- Get comfortable with C# syntax, types and control flow, coming from JavaScript/TypeScript
- Model data with classes, records, enums and interfaces
- Query collections with LINQ
- Write unit tests with xUnit
- Build a REST API with ASP.NET Core, backed by a SQLite database through Entity Framework Core
- Use `async`/`await` and handle errors the .NET way
- Ship something you can show: a tested, documented, deployed API for your portfolio

When complete, you'll have a **Job Tracker API**: a backend that stores your job applications (company, role, status, dates, notes) and gives you stats like "how many applications are waiting on a reply". It's small, real and easy to talk about in an interview, and it can sit behind a React front end later.

The challenge builds one project from start to finish. Each step adds a piece, so by the end you have a single repo, not a folder of throwaway exercises.

```
JobTracker/
├── JobTracker.Core/      <- your classes, enums, interfaces and logic (class library)
├── JobTracker.Console/   <- a quick playground app for steps 1 to 5
├── JobTracker.Api/       <- the ASP.NET Core Web API (steps 8 onwards)
└── JobTracker.Tests/     <- xUnit tests
```

## Setup

### 0. Installation and project creation

- [ ] Install the .NET SDK on your Mac, check it works, and create the solution and first projects
  <details style="padding-left: 2em">
    <summary>More about getting started</summary>

  1. Install the current LTS .NET SDK. Either download the macOS installer from Microsoft's .NET download page (pick **Arm64** for an Apple Silicon Mac, **x64** for Intel), or use Homebrew:

     ```sh
     brew install --cask dotnet-sdk
     ```

  2. Open a new terminal and check it:

     ```sh
     dotnet --version
     ```

  3. In VS Code, install the **C# Dev Kit** extension (it adds IntelliSense, debugging and a test explorer).

  4. Create the solution and projects:

     ```sh
     mkdir JobTracker && cd JobTracker
     git init
     dotnet new gitignore
     dotnet new sln -n JobTracker
     dotnet new classlib -n JobTracker.Core
     dotnet new console -n JobTracker.Console
     dotnet new xunit -n JobTracker.Tests
     dotnet sln add JobTracker.Core JobTracker.Console JobTracker.Tests
     dotnet add JobTracker.Console reference JobTracker.Core
     dotnet add JobTracker.Tests reference JobTracker.Core
     ```

  5. Run the console app and the tests:

     ```sh
     dotnet run --project JobTracker.Console
     dotnet test
     ```

  | You know this (JS)        | This is the .NET version          |
  | ------------------------- | --------------------------------- |
  | `npm init`                | `dotnet new <template>`           |
  | `package.json`            | `*.csproj`                        |
  | `npm install <pkg>`       | `dotnet add package <pkg>`        |
  | `npm run dev`             | `dotnet run` / `dotnet watch`     |
  | `npm test` (Vitest/Jest)  | `dotnet test` (xUnit)             |
  | a monorepo with workspaces | a solution (`.sln`/`.slnx`) with projects |

  </details>

- [ ] Commit early and often. Make your first commit now, then one at the end of each numbered step

---

## Things to consider

<details>
  <summary>Important tips for completing the challenge</summary>

- C# is **statically typed** and **compiled**. Many mistakes you'd find at runtime in JS show up as red squiggles before you run anything. Read the compiler error; it usually tells you exactly what's wrong.
- `dotnet watch` (or `dotnet watch --project JobTracker.Api`) re-runs your app when you save, like `nodemon` or Vite's dev server.
- Naming: `PascalCase` for classes, methods and properties, `camelCase` for local variables and parameters, `_camelCase` for private fields.
- Nullable reference types are on by default. A `string?` might be null; a `string` shouldn't be. Treat the warnings as help, not noise.
- Don't try to learn everything at once. Get each step working, commit, then move on. The stretch goals will still be there.
- Use Microsoft Learn's C# and ASP.NET Core docs as your main reference.

</details>

## Requirements

### 1. Types, variables and your first model

- [ ] As a job seeker, I want each application to have a company, role, location, date applied and status, so I can keep track of where I've applied
  <details style="padding-left: 2em">
    <summary>More about types and models</summary>

  In `JobTracker.Core`, create:

  - an `enum` called `ApplicationStatus` with values like `Applied`, `Interviewing`, `Offer`, `Rejected`, `Ghosted`
  - a `class` called `JobApplication` with properties: `Id` (`int`), `Company` (`string`), `Role` (`string`), `Location` (`string`), `DateApplied` (`DateOnly`), `Status` (`ApplicationStatus`), `Notes` (`string?`), `SalaryMin` and `SalaryMax` (`decimal?`)

  ```ts
  // TypeScript you already know
  type Status = 'applied' | 'interviewing' | 'offer'
  interface JobApplication { company: string; notes?: string }
  ```

  ```csharp
  // The C# shape of the same idea
  public enum ApplicationStatus { Applied, Interviewing, Offer }
  public class JobApplication
  {
      public string Company { get; set; } = "";
      public string? Notes { get; set; }
  }
  ```

  In `JobTracker.Console/Program.cs`, create three applications (use real companies you've applied to if you like) and print them with string interpolation: `$"{app.Role} at {app.Company}"`.

  Things to try: `var` vs an explicit type, `int` vs `decimal` vs `double`, and what happens when you assign a `string` to an `int`.

  </details>

### 2. Control flow

- [ ] As a job seeker, I want to see a friendly label and a "days since applied" count for each application, so I know which ones to follow up
  <details style="padding-left: 2em">
    <summary>More about control flow</summary>

  - Loop over your applications with `foreach` and print each one.
  - Work out the days since applying (hint: `DateOnly.FromDateTime(DateTime.Today)` and `DayNumber`).
  - Use `if`/`else` to print "Follow up!" when an application is still `Applied` after 10 days.
  - Use a `switch` **expression** to turn each `ApplicationStatus` into a label with an emoji, for example `ApplicationStatus.Offer => "Offer 🎉"`.

  `switch` expressions are like a tidy, type-checked lookup object in JS. The compiler warns you if you forget a case.

  </details>

### 3. Methods and the class library

- [ ] As a developer, I want my logic in reusable methods inside `JobTracker.Core`, so the console app and (later) the API can share it
  <details style="padding-left: 2em">
    <summary>More about methods</summary>

  - Move "days since applied" and "needs follow up" into methods on `JobApplication`, for example `public int DaysSinceApplied(DateOnly today)`.
  - Passing `today` in (instead of reading the clock inside the method) makes it easy to test in step 6.
  - Try an expression-bodied method: `public bool IsActive() => Status is ApplicationStatus.Applied or ApplicationStatus.Interviewing;`
  - Try an optional parameter, such as `int followUpAfterDays = 10`.

  ```js
  // JS
  function daysSince(date, today = new Date()) { ... }
  ```

  ```csharp
  // C#: every parameter and return value has a type
  public int DaysSince(DateOnly today, int offset = 0) { ... }
  ```

  </details>

### 4. Collections: List and Dictionary

- [ ] As a job seeker, I want to add, find and remove applications, and count them by status
  <details style="padding-left: 2em">
    <summary>More about collections</summary>

  - Store your applications in a `List<JobApplication>` (like a JS array, but every item is a `JobApplication`).
  - Use `.Add`, `.Remove`, `.Count` and `.Find(a => a.Id == 2)`.
  - Build a `Dictionary<ApplicationStatus, int>` that counts applications per status (like a JS object used as a map). Look up `TryGetValue` and why it's safer than indexing straight in.
  - Print the counts.

  </details>

### 5. Interfaces and a repository

- [ ] As a developer, I want my code to depend on an interface for storing applications, so I can swap an in-memory list for a real database later without changing anything else
  <details style="padding-left: 2em">
    <summary>More about interfaces</summary>

  - In `JobTracker.Core`, create an interface `IJobApplicationRepository` with methods: `GetAll()`, `GetById(int id)`, `Add(JobApplication app)`, `Update(JobApplication app)` and `Delete(int id)`.
  - Create `InMemoryJobApplicationRepository` that implements it with a `List<JobApplication>` and gives each new application the next `Id`.
  - Change your console app to use the interface type: `IJobApplicationRepository repo = new InMemoryJobApplicationRepository();`

  An interface in C# is a **contract**: any class that says it implements `IJobApplicationRepository` must have those methods. It's the same idea as a TypeScript interface, but the compiler checks it on classes too. This is the idea that makes the API in step 8 testable, and it comes up a lot in .NET interviews.

  </details>

### 6. Unit testing with xUnit

- [ ] As a developer, I want tests for my logic, so I can change things with confidence
  <details style="padding-left: 2em">
    <summary>More about testing</summary>

  - In `JobTracker.Tests`, write a test with `[Fact]` for `DaysSinceApplied`, and one for "needs follow up" being `true` and `false`.
  - Use `[Theory]` with `[InlineData(...)]` to check the status labels from step 2 with several inputs in one test.
  - Test the in-memory repository: adding gives an `Id`, deleting removes it, `GetById` on a missing id returns `null`.
  - Use the **Arrange, Act, Assert** layout in each test.
  - Run `dotnet test`, then try the Testing panel in VS Code.

  ```js
  // Vitest
  test('adds an application', () => { expect(repo.getAll()).toHaveLength(1) })
  ```

  ```csharp
  // xUnit
  [Fact]
  public void Add_GivesTheApplicationAnId() { Assert.Single(repo.GetAll()); }
  ```

  </details>

### 7. LINQ

- [ ] As a job seeker, I want a stats summary: total applications, how many are active, the response rate, my top companies and applications waiting more than two weeks
  <details style="padding-left: 2em">
    <summary>More about LINQ</summary>

  LINQ is how C# does what you'd do with `.filter`, `.map`, `.reduce` and `.sort` in JS.

  | JS                          | LINQ                          |
  | --------------------------- | ----------------------------- |
  | `.filter(a => ...)`         | `.Where(a => ...)`            |
  | `.map(a => ...)`            | `.Select(a => ...)`           |
  | `.find(a => ...)`           | `.FirstOrDefault(a => ...)`   |
  | `.some(a => ...)`           | `.Any(a => ...)`              |
  | `.sort(...)`                | `.OrderBy(...)` / `.OrderByDescending(...)` |
  | `.length` after a filter    | `.Count(a => ...)`            |
  | grouping with `reduce`      | `.GroupBy(a => a.Status)`     |

  - Create an `ApplicationStats` **record** (`public record ApplicationStats(int Total, int Active, double ResponseRate, ...)`) and a `StatsService` that builds it from a list of applications using LINQ.
  - Response rate means: applications that moved past `Applied` (to anything but `Ghosted`), divided by the total.
  - Write tests for `StatsService` too, including what happens with an empty list (no dividing by zero!).

  </details>

### 8. Your first Web API

- [ ] As a front end developer, I want HTTP endpoints for applications, so a React app (or Postman) can use them
  <details style="padding-left: 2em">
    <summary>More about the API</summary>

  ```sh
  dotnet new webapi -n JobTracker.Api
  dotnet sln add JobTracker.Api
  dotnet add JobTracker.Api reference JobTracker.Core
  dotnet watch --project JobTracker.Api
  ```

  The template uses **minimal APIs**, which will feel familiar from Express:

  ```js
  // Express
  app.get('/api/applications/:id', (req, res) => { ... })
  ```

  ```csharp
  // ASP.NET Core minimal API
  app.MapGet("/api/applications/{id}", (int id, IJobApplicationRepository repo) => ...);
  ```

  - Register your repository for **dependency injection** in `Program.cs`: `builder.Services.AddSingleton<IJobApplicationRepository, InMemoryJobApplicationRepository>();` (singleton for now so the list survives between requests).
  - Delete the sample weather endpoint.
  - Add endpoints:
    - `GET /api/applications` (all)
    - `GET /api/applications/{id}` (one, or `404` with `Results.NotFound()`)
    - `POST /api/applications` (create, returns `201` with `Results.Created(...)`)
    - `PUT /api/applications/{id}` (update)
    - `DELETE /api/applications/{id}` (returns `204`)
    - `GET /api/stats` (your `ApplicationStats` from step 7)
  - Group them with `app.MapGroup("/api/applications")`.
  - Test each one with the `.http` file the template gives you (VS Code can send requests from it), or with Postman or `curl`.

  </details>

### 9. A real database with Entity Framework Core

- [ ] As a job seeker, I want my applications to still be there after I restart the server
  <details style="padding-left: 2em">
    <summary>More about EF Core</summary>

  EF Core is an ORM: it plays the role Knex played in your JS projects, but you work with C# classes instead of writing table builders and queries by hand.

  ```sh
  dotnet add JobTracker.Api package Microsoft.EntityFrameworkCore.Sqlite
  dotnet add JobTracker.Api package Microsoft.EntityFrameworkCore.Design
  dotnet tool install --global dotnet-ef
  ```

  - Create a `JobTrackerDbContext` with a `DbSet<JobApplication> Applications`.
  - Register it in `Program.cs` with `builder.Services.AddDbContext<JobTrackerDbContext>(options => options.UseSqlite("Data Source=jobtracker.db"))`. Then move that connection string into `appsettings.json`.
  - Create `EfJobApplicationRepository` that implements your interface with the `DbContext`, and swap the registration over to it with `AddScoped`. Your endpoints shouldn't need to change. That's the payoff from step 5.
  - Create and apply a migration (like a Knex migration):

    ```sh
    dotnet ef migrations add InitialCreate --project JobTracker.Api
    dotnet ef database update --project JobTracker.Api
    ```

  - Add `jobtracker.db` to your `.gitignore`.
  - Seed a few applications so the API isn't empty on first run (look up `HasData` or seeding in EF Core).

  </details>

### 10. async/await

- [ ] As a developer, I want my database calls to be asynchronous, so the server can handle other requests while it waits
  <details style="padding-left: 2em">
    <summary>More about async</summary>

  Good news: this works almost exactly like JS.

  ```js
  // JS
  async function getAll() { return await db('applications') }
  ```

  ```csharp
  // C#: a Task<T> is .NET's Promise<T>
  public async Task<List<JobApplication>> GetAllAsync() => await _db.Applications.ToListAsync();
  ```

  - Change the interface methods to return `Task` / `Task<T>` and rename them with an `Async` suffix (a .NET convention).
  - Use EF Core's async methods: `ToListAsync`, `FindAsync`, `SaveChangesAsync`.
  - Make your endpoint handlers `async` and `await` the repository.
  - Update the in-memory repository and your tests to match (xUnit tests can be `async Task` too).

  </details>

### 11. Validation and error handling

- [ ] As an API user, I want clear error responses when I send bad data or ask for something that doesn't exist
  <details style="padding-left: 2em">
    <summary>More about exceptions and validation</summary>

  - Create request types (DTOs) as records, such as `CreateApplicationRequest`, so clients can't set `Id` themselves.
  - Validate input: `Company` and `Role` are required, `SalaryMin` can't be more than `SalaryMax`, `DateApplied` can't be in the future. Return `400` with `Results.ValidationProblem(...)` when it's wrong.
  - Throw a custom exception (for example `ApplicationNotFoundException : Exception`) from the repository and catch it with `try`/`catch` in the endpoint, or handle it in one place with global error handling (look up `UseExceptionHandler` and `ProblemDetails`).
  - Make sure unexpected errors return a `500` without leaking a stack trace.

  `try`/`catch`/`finally` looks the same as JS. The difference is that C# exceptions have types, so you can `catch (ApplicationNotFoundException ex)` separately from other errors.

  </details>

### 12. Make it portfolio ready

- [ ] As a hiring manager, I want to understand this project in under a minute and try it myself
  <details style="padding-left: 2em">
    <summary>More about showing it off</summary>

  - Turn on CORS for your React dev server's address (`builder.Services.AddCors(...)` and `app.UseCors(...)`) so a front end can call the API.
  - Add interactive API docs so a reviewer can try every endpoint in the browser. The template already produces an OpenAPI document in Development; add a UI for it (look up Scalar or Swagger UI for ASP.NET Core).
  - Push the repo to GitHub with a clear name (for example `job-tracker-api`).
  - Replace this challenge README with **your own** project README:
    - one sentence on what it does and why you built it
    - tech stack (C#, ASP.NET Core, EF Core, SQLite, xUnit)
    - a screenshot or GIF of the API docs page
    - how to run it locally and how to run the tests
    - the list of endpoints
    - what you'd do next
  - Add the project to your portfolio site, next to Flow State.

  </details>

## Stretch

<details>
  <summary>More about stretch challenges</summary>

- [ ] Add **integration tests** that call the real endpoints with `WebApplicationFactory` (from `Microsoft.AspNetCore.Mvc.Testing`)
- [ ] Add filtering and sorting with query strings: `GET /api/applications?status=Interviewing&sort=dateApplied`
- [ ] Add an `Interview` model (date, type, notes) with a one-to-many relationship to `JobApplication`, and an endpoint for upcoming interviews
- [ ] Add a GitHub Actions workflow that runs `dotnet build` and `dotnet test` on every push, and put the status badge in your README
- [ ] Containerise it with a `Dockerfile` and deploy it to a host that runs .NET or Docker (Render and Azure App Service both do). Vercel, where your portfolio lives, doesn't run .NET servers
- [ ] Swap SQLite for PostgreSQL (look up `Npgsql.EntityFrameworkCore.PostgreSQL`)
- [ ] Build a small React front end for it (a list, an add form and a stats panel), and link both repos from your portfolio
- [ ] Rewrite the endpoints with controllers (`dotnet new webapi --use-controllers`) to see the other common style. Many .NET job codebases use controllers, so it's worth knowing both

</details>

## Reflection

<details>
  <summary>Questions to answer once you're done (great interview prep)</summary>

- What surprised you most moving from JavaScript to C#?
- Why did you put an interface in front of the repository, and what did it let you do later?
- What's the difference between `AddSingleton`, `AddScoped` and `AddTransient`, and which did you use where?
- What is a `Task`, and how is it like a JS `Promise`?
- What's one thing you'd change if you started this project again?

Write your answers in a `REFLECTION.md` or in your project README. Being able to explain these choices in your own words is exactly what a graduate .NET interview will ask for.

</details>

---

Built to practise .NET fundamentals in the style of Dev Academy Aotearoa challenges.
