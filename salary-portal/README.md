# CDX Salary Portal — Backend (.NET)

ASP.NET Core (C#, .NET 8) Web API for the CDX Salary Portal. Employees log in to
view and download their own monthly salary slips; HR/Finance manage and publish
them. See [`CDX_Salary_Portal_Plan.md`](../CDX_Salary_Portal_Plan.md) for the
full plan and architecture (this PR scaffolds the backend starter).

## Solution layout

```
CDX.SalaryPortal.sln
├── CDX.SalaryPortal.Api            ASP.NET Core Web API (controllers, auth, Swagger)
├── CDX.SalaryPortal.Application    Services, DTOs, abstractions (use-cases)
├── CDX.SalaryPortal.Domain         Entities + enums (no external dependencies)
└── CDX.SalaryPortal.Infrastructure EF Core DbContext, migrations, storage adapter
```

Layering: `Api → Application → Domain`, with `Infrastructure` implementing the
Application abstractions (repositories, document storage) over SQL Server.

## Tech

- **Backend:** ASP.NET Core Web API (.NET 8 LTS)
- **DB:** Microsoft SQL Server via **Entity Framework Core**
- **Auth:** ASP.NET Core Identity + JWT bearer (OIDC/Entra ID planned for SSO)
- **Storage:** `IDocumentStorage` abstraction; `LocalDocumentStorage` for dev,
  Azure Blob / S3 (SAS / pre-signed URLs) in production
- **API docs:** Swagger / OpenAPI

## Configuration

Set via `appsettings.json` / environment / user-secrets (never commit real secrets):

- `ConnectionStrings:SqlServer` — SQL Server connection string
- `Jwt:Key` — signing key (≥ 32 bytes); also `Issuer`, `Audience`, `ExpiryMinutes`
- `Storage:LocalRoot`, `Storage:DownloadLinkMinutes`

## Prerequisites

- .NET 8 SDK
- A SQL Server instance (local, Docker, Azure SQL, or AWS RDS). Quick local one:

  ```bash
  docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Your_password123" \
    -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
  ```

## Run

```bash
# from salary-portal/
dotnet build

# apply migrations (also done automatically at startup in Development)
dotnet ef database update \
  --project CDX.SalaryPortal.Infrastructure \
  --startup-project CDX.SalaryPortal.Api

dotnet run --project CDX.SalaryPortal.Api
```

Swagger UI is served at `/swagger` in Development. In Development the database is
migrated and seeded with a demo employee:

- email: `asha@cdx.example`
- password: `Demo!Passw0rd`

## API (current scaffold)

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/login` | anonymous | Returns a JWT for valid credentials |
| GET | `/api/me/payslips?year=2026` | employee | List own **published** slips |
| GET | `/api/me/payslips/{id}` | employee | Own slip detail (earnings/deductions) |
| GET | `/api/me/payslips/{id}/download` | employee | Short-lived download link |

Every `/api/me/...` endpoint is scoped to the logged-in employee — a user can
only ever access their own slips. HR/Finance admin endpoints (employee mgmt,
upload, publish) are the next milestone (see the plan doc).

## Security notes

- The browser never talks to SQL Server — only the API does, over an encrypted
  connection with EF Core (parameterized queries only).
- Authorization is enforced in the API (per-record ownership + roles); the DB
  enforces integrity.
- PDFs live in private storage and are served via short-lived signed URLs, never
  public links.
- Use a least-privilege DB login and store secrets in a vault / managed identity.
