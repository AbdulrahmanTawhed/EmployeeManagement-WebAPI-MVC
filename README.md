# Employee Management — Web API + MVC (.NET 10, no database)

## Structure
- **EmployeeManagement.Api** — ASP.NET Core Web API. Full CRUD on Employee, stored in an
  in-memory `static List<Employee>` (no EF Core, no Migration, no database).
  Swagger UI is available at `/swagger` when running in Development.
- **EmployeeManagement.Mvc** — ASP.NET Core MVC client. Has no data of its own; every
  action calls the Web API through `HttpClient` (registered via `AddHttpClient` /
  Dependency Injection in `Program.cs`).

## How to open
1. Extract this zip.
2. Double-click `EmployeeManagement.sln` to open both projects in Visual Studio 2022+
   (needs the .NET 10 SDK installed).

## Run both projects together (required)
The MVC site calls the API over HTTP, so both must be running at the same time.

1. Right-click the **Solution** (top of Solution Explorer) → **Configure Startup Projects**.
2. Choose **Multiple startup projects**.
3. Set both `EmployeeManagement.Api` and `EmployeeManagement.Mvc` to **Start**.
4. Click OK, then press **F5**.

Two browser tabs will open:
- API tab → `https://localhost:7123/swagger` (try the endpoints directly here)
- MVC tab → `https://localhost:7256/` (the actual UI: Home dashboard, Employees list, etc.)

## If you get "connection refused" / "target machine actively refused it"
This means the MVC project tried to call the API while the API wasn't running, or the
port numbers don't match.

- Check the real port of the API in `EmployeeManagement.Api/Properties/launchSettings.json`
  (`applicationUrl`, the `https://localhost:XXXX` part).
- Make sure that exact port is set in `EmployeeManagement.Mvc/appsettings.json` under
  `ApiSettings:BaseUrl`.
- Make sure the API project is actually set to **Start** in "Configure Startup Projects"
  (step above) — this is the #1 cause of this error.

## Entities and CRUD coverage
All four entities now have full CRUD (API endpoints + MVC pages), each following the exact
same in-memory pattern as `Employee`:

| Entity          | API routes                                                              | MVC pages                                  |
|------------------|--------------------------------------------------------------------------|---------------------------------------------|
| Employee         | `GET/POST /api/employees`, `GET/PUT/DELETE /api/employees/{id}`         | `/Employee` (Index/Details/Create/Edit/Delete) |
| Department       | `GET/POST /api/departments`, `GET/PUT/DELETE /api/departments/{id}`     | `/Department` (Index/Details/Create/Edit/Delete) |
| Project          | `GET/POST /api/projects`, `GET/PUT/DELETE /api/projects/{id}`           | `/Project` (Index/Details/Create/Edit/Delete) |
| EmployeeProject (many-to-many assignment) | `GET /api/employeeprojects`, `GET /api/employeeprojects/employee/{id}`, `GET /api/employeeprojects/project/{id}`, `POST /api/employeeprojects`, `DELETE /api/employeeprojects/{employeeId}/{projectId}` | `/EmployeeProject` (Index/Create/Delete) |

Referential integrity is handled manually (no EF Core, no cascade delete built into a
database) in the controllers:
- Deleting a **Department** clears `DepartmentId`/`DepartmentName` on any employee that was in it.
- Deleting a **Project** removes all `EmployeeProject` assignments pointing at it.
- Deleting an **Employee** removes all `EmployeeProject` assignments pointing at them.
- Editing a Department/Project name also refreshes the "flattened" name copy stored on
  related Employee/EmployeeProject records.

## No database, on purpose
There is no Migration and no SQL Server here. Data lives in
`EmployeeManagement.Api/Data/EmployeeRepository.cs` as a static in-memory list, seeded
with 9 employees across 3 departments. It behaves like a real CRUD (add/edit/delete
persist while the API process is running), but resets to the seed data whenever the API
is restarted.

## Support chat (n8n webhook)
The original n8n Cloud demo trial webhook URL that was previously hardcoded here has
expired and is no longer in the repository. Support chat is disabled by default until a
webhook URL is configured.

To enable support chat, set the n8n webhook URL using one of these (the first match wins):

- `dotnet user-secrets set "N8n:WebhookUrl" "<your-n8n-webhook-url>"` (recommended for local development)
- `"N8n": { "WebhookUrl": "<your-n8n-webhook-url>" }` in `appsettings.json`
- The `N8N_WEBHOOK_URL` environment variable

The value must be an absolute `http` or `https` URL. If it is unset, empty, or invalid,
the MVC app still starts and `SupportChatService.SendMessageAsync` returns
`"Support chat is not configured."` instead of crashing.
