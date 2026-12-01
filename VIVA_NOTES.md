# StudySpace – architecture explained for the viva

**Pattern:** MVC + Repository. Browser -> Controller -> Repository (Dapper) -> SQL Server. Controllers never contain SQL.

| Layer | Folder | Job |
|---|---|---|
| Model | `Models/` | Plain classes that match tables (`StudyTask`, `StudyNote`, `StudySession`) + `ApplicationUser` (Identity) |
| ViewModel | `Models/ViewModels/` | Shapes of data a page needs (dashboard stats, register form, etc.) |
| Interface | `Interfaces/` | `ITaskRepository`, `INoteRepository`, `IStudySessionRepository` – the "contract" |
| Repository | `Repositories/` | The only place with SQL. Parameterised Dapper queries |
| Data | `Data/` | `DbConnectionFactory` (opens connections), `ApplicationDbContext` (Identity only), `DatabaseInitializer` (creates tables) |
| Controller | `Controllers/` | Receive requests, call repositories, return a View or JSON |
| View | `Views/` | Razor pages. `_Layout` = sidebar/topbar shell shared by all pages |
| JS | `wwwroot/js/` | `fetch()` calls (AJAX) for tasks, notes, timer |

**Dependency Injection:** `Program.cs` registers `ITaskRepository -> TaskRepository` etc. Controllers ask for the interface in their constructor and ASP.NET supplies the object. This makes code loosely coupled and testable.

**Why Dapper + EF Core together?** Identity (login, password hashing) is built on EF Core, so EF is used only for Identity tables. All project data uses Dapper as required.

**Security answers**
- Passwords: hashed by Identity (PBKDF2), never stored in plain text.
- Authorisation: `[Authorize]` on `BaseController`; every SQL query has `WHERE UserId = @UserId` and the id comes from the login cookie, not from the browser.
- SQL injection: all values are parameters; the only dynamic SQL (ORDER BY) picks from a fixed whitelist.
- CSRF: anti-forgery token on every POST, including fetch calls (sent in the `RequestVerificationToken` header).
- XSS: all user text is HTML-escaped in JS (`esc()`) and by Razor.

**Identity customisation:** `ApplicationUser` adds FullName, University, Major, DailyGoalMinutes, CreatedAt. `AppClaimsPrincipalFactory` puts the full name in the login cookie. Password rules and lockout are set in `Program.cs`.

**AJAX flow (tasks):** page loads -> `tasks.js` calls `GET /Tasks/List` -> server returns JSON -> JS draws rows. Add/edit = `POST /Tasks/Save`, tick = `POST /Tasks/Toggle`, delete = `POST /Tasks/Delete`; then the list refreshes without reloading the page.

**Pomodoro:** `focus.js` counts down using `Date.now()`. When a focus session reaches 0 it POSTs to `/Focus/Complete`, which inserts a row into `StudySessions`. Stats and charts are SQL aggregates of that table.

**Database:** `StudyTasks`, `StudyNotes`, `StudySessions`, each with a primary key, a foreign key to `AspNetUsers(Id)` (ownership) and an index on `UserId`. Sessions optionally link to a task.

---

## Milestone additions

**Generic repository.** `IRepository<T>` defines Get/GetAll/Add/Update/Delete once. `Repository<T>` implements it with Dapper: it reads the class with reflection and builds the SQL one time per type (table = class name + "s"; columns = properties; `[DbManaged]` columns such as `CreatedAt` are skipped on INSERT/UPDATE; `[NotMapped]` is ignored). `TaskRepository`, `NoteRepository` and `StudySessionRepository` inherit from it, so they only contain their special queries (search, stats, charts). Two methods are `override`n on purpose: task delete (unlinks sessions first) and note update (refreshes `UpdatedAt`). Why generic? Less duplicated code, one place to fix bugs, one place that enforces `WHERE UserId = @UserId`.

**View components.** Like a partial view with its own C# class (can use dependency injection and talk to services). `StatCards` and `UpcomingDeadlines` render dashboard widgets; `NotificationBell` renders the bell in the layout. Called with `@await Component.InvokeAsync("Name")`.

**Session.** Server-side state per browser, identified by a cookie, stored in memory (`AddDistributedMemoryCache`). Used for: the last focus task you picked, "overdue reminder shown" flag, and the latest 10 notifications. Cleared on login/logout so users never see each other's data.

**SignalR.** A persistent connection (WebSocket, or long polling as fallback) between browser and server. `NotificationHub` is the endpoint; `NotificationService` uses `IHubContext` to push a message to `Clients.User(userId)`, i.e. all open tabs of that student. The browser (`notifications.js`) receives `ReceiveNotification` and shows a toast and updates the bell.

**In-memory cache.** `StatsService` wraps the heavy aggregate queries with `IMemoryCache`. Each student has one `CancellationTokenSource`; `Invalidate(userId)` cancels it and every cached entry of that student expires immediately. Entries also expire after 5 minutes. Cache = speed; invalidation = correctness.

**Azure.** Azure SQL Database replaces LocalDB, Azure App Service hosts the app, and the connection string is set in App Service configuration (overrides `appsettings.json`). `EnableRetryOnFailure` handles short Azure SQL connection hiccups. See `AZURE.md`.
