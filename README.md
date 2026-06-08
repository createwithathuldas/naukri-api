# Naukri Clone — .NET Web API

ASP.NET Core 8 Web API clone of [Naukri.com](https://www.naukri.com) with job seeker, recruiter, and admin features.

## Project Structure

```
NaukriClone.Api/
├── Controllers/       # API endpoints (62 routes)
├── Data/              # ApplicationDbContext + seed data
├── DTOs/              # Request/response models
├── Enums/             # WorkStatus, JobType, ApplicationStatus, etc.
├── Extensions/        # Claims helpers
├── Helpers/           # JSON + ID utilities
├── Middleware/        # Global exception handling
├── Models/            # EF Core entities
└── Services/          # Business logic + JWT + file storage
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Quick Start

```bash
cd NaukriClone.Api
dotnet restore
dotnet run
```

Open Swagger UI: `https://localhost:5001/swagger`

## Seed Accounts

| Role      | Email                  | Password       |
|-----------|------------------------|----------------|
| Job Seeker| athul@example.com      | Secret@123     |
| Recruiter | ravi@techcorp.com      | Recruiter@123  |
| Admin     | admin@naukriclone.com  | Admin@123      |

## API Groups (62 endpoints)

| Group                    | Base Route              | Auth        |
|--------------------------|-------------------------|-------------|
| Auth                     | `/api/auth`             | Public/JWT  |
| User Profile             | `/api/user`             | USER_TOKEN  |
| Jobs                     | `/api/jobs`             | Mixed       |
| Applications             | `/api/applications`     | USER_TOKEN  |
| Contests                 | `/api/contests`         | Mixed       |
| Prepare                  | `/api/prepare`          | Mixed       |
| Resume                   | `/api/resume`           | USER_TOKEN  |
| Recruiter Auth/Profile   | `/api/recruiter`        | RECRUITER   |
| Recruiter Jobs           | `/api/recruiter/jobs`   | RECRUITER   |
| Recruiter Applicants     | `/api/recruiter/applicants` | RECRUITER |
| Admin                    | `/api/admin`            | ADMIN_TOKEN |

## Authentication

Protected routes require:

```
Authorization: Bearer <jwt_token>
```

Obtain a token via `POST /api/auth/login` or `POST /api/recruiter/login`.

## Database

SQLite file `naukri_clone.db` is created automatically on first run with seed data.

To use SQL Server, update `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=NaukriClone;Trusted_Connection=True;TrustServerCertificate=True"
}
```

And change `UseSqlite` to `UseSqlServer` in `Program.cs`.

## Features Implemented

### Job Seeker (Applicant)
- Register / Login (password, OTP, Google stub)
- Profile with completion %, photo/resume upload, performance metrics
- Job search, categories, recommended jobs, apply, save, alerts
- Application tracking, invites, status summary
- Contests (CodeQuezt, DataQuezt) — list, enroll, results
- Prepare — Rolesense, NCAT, Expert Speak, Interview Q&A, Career Guidance
- Resume maker with templates
- Notifications

### Recruiter
- Register / Login, profile management
- Post, edit, close, repost jobs
- View/filter applicants, update status, contact, bulk invites
- Dashboard and notifications

### Admin
- User management (list, ban/suspend)
- Job moderation (approve/reject/remove)
- Platform analytics
