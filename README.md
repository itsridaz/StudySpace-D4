# StudySpace – Deliverable 3

ASP.NET Core MVC (.NET 10) · C# · Dapper · Repository pattern · ASP.NET Core Identity · SQL Server · Bootstrap 5 · fetch/AJAX

## 1. Install (once)
- Visual Studio 2026 with the **ASP.NET and web development** workload
- SQL Server LocalDB (comes with Visual Studio) – for IIS use SQL Server Express instead (see section 4)
- Internet connection while using the site (Bootstrap, icons, fonts, Chart.js load from CDNs)

## 2. Run from Visual Studio
1. Open `StudySpace.csproj` (File > Open > Project/Solution).
2. Restore packages (automatic). Packages used: Dapper, Microsoft.Data.SqlClient, Microsoft.EntityFrameworkCore.SqlServer, Microsoft.AspNetCore.Identity.EntityFrameworkCore.
3. Check `appsettings.json` > `ConnectionStrings:DefaultConnection`.
4. Press **F5**. On first start the app creates the database `StudySpaceD3`, the Identity tables and the StudySpace tables automatically (`Data/DatabaseInitializer.cs`). `Database/Schema.sql` is a copy of the table script for reference.
5. Click **Get started**, register an account, and use the app.

## 3. Publish for IIS
1. Right-click the project > **Publish** > **Folder** > `C:\inetpub\StudySpace` > Configuration **Release**, Target framework **net10.0**, Deployment mode **Framework-dependent** > Publish.

## 4. IIS setup (beginner steps)
1. **Enable IIS**: Control Panel > Programs > Turn Windows features on or off > tick *Internet Information Services* (and *ASP.NET 4.8* is NOT required).
2. **Install the .NET 10 Hosting Bundle** (dotnet.microsoft.com > Download .NET 10 > *Hosting Bundle*). Then run `iisreset` in an Administrator command prompt.
3. **Database**: LocalDB does not work well with IIS. Install SQL Server Express, then in SSMS run:
   ```sql
   CREATE DATABASE StudySpaceD3;
   GO
   CREATE LOGIN [IIS APPPOOL\StudySpace] FROM WINDOWS;
   GO
   USE StudySpaceD3;
   CREATE USER [IIS APPPOOL\StudySpace] FOR LOGIN [IIS APPPOOL\StudySpace];
   ALTER ROLE db_owner ADD MEMBER [IIS APPPOOL\StudySpace];
   ```
   (Create the app pool in step 4 first, or the login creation fails.)
4. **Application pool**: IIS Manager > Application Pools > Add: name `StudySpace`, **.NET CLR version: No Managed Code**, Integrated pipeline. Then *Advanced Settings* > **Load User Profile = True** (keeps login cookies valid after restarts).
5. **Website**: Sites > Add Website: name `StudySpace`, application pool `StudySpace`, physical path `C:\inetpub\StudySpace`, port `8080`.
6. **Connection string**: edit `C:\inetpub\StudySpace\appsettings.json`:
   `Server=.\\SQLEXPRESS;Database=StudySpaceD3;Trusted_Connection=True;TrustServerCertificate=True;`
7. Browse to `http://localhost:8080`.

## 5. Troubleshooting
| Problem | Fix |
|---|---|
| HTTP Error 500.19 / 404.15 | Hosting Bundle missing – install it, run `iisreset` |
| HTTP Error 500.30 / 502.5 | App crashed at startup. In `web.config` set `stdoutLogEnabled="true"`, create a `logs` folder, read the log |
| Cannot open database / login failed | App pool user has no SQL permissions – redo step 3, check the connection string |
| Page has no styling or charts | The PC has no internet (CDN files blocked) |
| Logged out after every restart | *Load User Profile* is not True on the app pool |
| Site shows "Failed to determine the https port" in logs | Harmless – the project serves plain HTTP locally |

---

## 6. Milestone features (added in the 50% milestone update)

| Feature | Where to look |
|---|---|
| Generic repository `IRepository<T>` / `Repository<T>` | `Interfaces/IRepository.cs`, `Repositories/Repository.cs` (the 3 specific repositories inherit it) |
| View components | `ViewComponents/` + `Views/Shared/Components/` (StatCards, UpcomingDeadlines, NotificationBell) |
| ASP.NET Core Session | `Program.cs` (`AddSession`/`UseSession`), `FocusController` (remembers last task), `DashboardController` (one overdue reminder per login), `Services/SessionExtensions.cs` |
| SignalR notifications | `Hubs/NotificationHub.cs`, `Services/NotificationService.cs`, `wwwroot/js/notifications.js`, bell icon in the top bar |
| In-memory cache | `Services/StatsService.cs` (`IMemoryCache`, 5-minute expiry, cleared whenever you add/edit/complete/delete tasks or finish a session) |
| Azure | `AZURE.md` (Azure SQL + App Service), `/health` endpoint, SQL retry-on-failure |

**Try it:** open the site in two browser tabs, complete a task in one tab, and watch the toast + bell badge appear in both.

## 7. What you must install

**Nothing new for the code.** SignalR, Session and the memory cache are part of ASP.NET Core itself, so there are no new NuGet packages. The SignalR JavaScript client loads from a CDN (internet needed).

Needed on your PC:
1. Visual Studio 2026 with the **ASP.NET and web development** workload (add **Azure development** if you will publish to Azure)
2. **.NET 10 SDK** (comes with VS 2026)
3. SQL Server LocalDB (comes with Visual Studio) for local runs
4. For IIS only: IIS + .NET 10 Hosting Bundle + SQL Server Express (+ the Windows feature **WebSocket Protocol** so SignalR can use WebSockets; it falls back to long polling without it)
5. For Azure only: an Azure account (Azure for Students if your university email qualifies), see `AZURE.md`
6. Optional: SQL Server Management Studio (SSMS) to look at the database

NuGet packages (already in `StudySpace.csproj`, restored automatically): Dapper, Microsoft.Data.SqlClient, Microsoft.EntityFrameworkCore.SqlServer 10.x, Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.x.

**Known limits:** cache and session live in the memory of one server instance. That is fine for one IIS site or one Azure instance; scaling to several instances would need Azure Cache for Redis (session/cache) and Azure SignalR Service.
