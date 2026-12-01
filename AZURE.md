# Deploying StudySpace to Azure (App Service + Azure SQL)

You need an Azure account (Azure for Students gives free credit with a university email, no card needed) and Visual Studio 2026 (ASP.NET workload; the *Azure development* workload is recommended).

## 1. Resource group
Azure portal (portal.azure.com) > **Resource groups** > Create > name `rg-studyspace`, pick the region closest to you.

## 2. Azure SQL Database
1. **Create a resource > SQL Database**. Resource group `rg-studyspace`, database name **StudySpaceD3**.
2. **Server > Create new**: unique server name, *SQL authentication*, choose an admin login and a strong password (write them down).
3. Compute: choose the cheapest option (Basic, or the free/serverless offer if shown).
4. **Networking** tab: *Allow Azure services and resources to access this server* = **Yes**, and **Add current client IP address** = Yes.
5. Create. Then open the database > **Connection strings** > **ADO.NET (SQL authentication)** and copy it. Replace `{your_password}` with your password.

> Create the database in the portal first. On Azure the app only creates the *tables*, not the database itself.

## 3. App Service (the website)
1. **Create a resource > Web App**. Same resource group, a unique name (e.g. `studyspace-yourname`).
2. Publish: **Code**. Runtime stack: **.NET 10**. Operating system: Windows (simplest). Plan: Free F1 or Basic B1.
3. Create the app, then open it.
4. **Settings > Environment variables > Connection strings > Add**:
   - Name: `DefaultConnection`
   - Value: the connection string from step 2.5
   - Type: **SQLAzure**
   Save.
5. **Settings > Configuration > General settings**: **Web sockets = On** (live notifications), then Save.

## 4. Publish from Visual Studio
Right-click the project > **Publish** > **Azure** > **Azure App Service (Windows)** > sign in > pick your web app > Finish > **Publish**. The browser opens `https://<your-app>.azurewebsites.net`.

First load takes a few seconds: the app creates the Identity and StudySpace tables in Azure SQL automatically. Register an account and test.

Health check URL: `https://<your-app>.azurewebsites.net/health` returns `{"status":"Healthy"}`.

## 5. Troubleshooting
| Problem | Fix |
|---|---|
| HTTP 500.30 / "Application Error" | App Service > **Log stream** (or Diagnose and solve problems). Usually a wrong connection string |
| `Cannot open server ... Client with IP address ... is not allowed` | SQL server > Networking > add firewall rule / allow Azure services |
| `Login failed for user` | Wrong admin login/password in the connection string |
| `Cannot open database "StudySpaceD3"` | You did not create the database in step 2, or the name differs from `Initial Catalog` |
| .NET 10 not offered in the runtime list | Visual Studio publish profile > *Show all settings* > Deployment mode **Self-contained** and target runtime `win-x64`, then publish again |
| Notifications do not appear live | Web sockets = Off (step 3.5). They still work via fallback but can be slow |
| Logged out / counters reset after scaling out | Cache and session are in memory of one instance. Keep the plan to **1 instance** (or add Azure Cache for Redis) |

## 6. Cost control
When you are finished (e.g. after the viva), delete the whole **rg-studyspace** resource group to stop all charges.
