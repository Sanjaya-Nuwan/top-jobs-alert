# TopJobs.lk Job Alert System - Implementation Document

## Project Overview

A .NET backend with Angular frontend that allows users to configure job alert triggers based on categories and filters from [topjobs.lk](https://www.topjobs.lk). The system scrapes job listings on a schedule and emails matching results to users.

---

## Architecture

- **Pattern**: Clean Architecture (Domain → Application → Infrastructure → API)
- **Backend**: .NET 8 Web API
- **Frontend**: Angular 18+ (separate phase)
- **Database**: PostgreSQL with EF Core
- **Background Jobs**: Hangfire
- **Authentication**: JWT with refresh tokens

---

## Functional Requirements

### 1. User Management

- [x] User registration with email verification
- [x] User login with JWT access token + refresh token
- [x] Password reset via email
- [x] User profile (name, email, notification preferences)

### 2. Category & Filter Management

- [x] Seed job categories from topjobs.lk:
  - IT-Software/DB/QA/Web/Graphics/GIS
  - IT-Hardware/Networks/Systems
  - Accounting/Auditing/Finance
  - Banking & Financial Services
  - Engineering
  - Human Resources/Recruitment
  - Marketing/Advertising/Sales
  - Manufacturing/Operations
  - Healthcare/Medical/Pharmaceutical
  - Education/Training
  - Legal
  - Logistics/Transport/Warehousing
  - Hotel/Restaurant/Tourism
  - Media/Advertising/Communication
  - Construction/Architecture
  - Agriculture/Farming
  - Customer Service/Call Centre
  - Top Management
  - Others

- [x] Seed job filters (employer types):
  - Government Jobs
  - NGO/INGO
  - Private Sector
  - Semi-Government
  - Foreign Jobs
  - All

### 3. Trigger Configuration

- [x] User creates a trigger with:
  - One or more categories (multi-select)
  - One or more filters (multi-select)
  - Schedule frequency (daily, every 6 hours, every 12 hours)
  - Active/Inactive toggle
- [x] User can have multiple triggers
- [x] User can edit/delete triggers
- [x] System calculates next run time based on cron expression

### 4. Web Scraping

- [x] Scrape topjobs.lk vacancy pages by functional area (category)
- [x] Filter results by employer type
- [x] Extract: Job Title, Company Name, Job URL, Closing Date
- [x] Handle pagination if applicable
- [x] Rate-limit requests (5-10 second delay between pages)
- [x] Rotate User-Agent headers
- [x] Store scraped jobs with deduplication (by URL)

### 5. Email Notification

- [x] Send HTML email with job listing table
- [x] Include: Job Title (linked), Company, Closing Date
- [x] Group by category in email body
- [x] Track email sent status per job per trigger
- [x] Configurable SMTP (Gmail/SendGrid/custom)

### 6. Background Job Engine

- [x] Hangfire with PostgreSQL storage
- [x] Recurring job per active trigger (based on user-selected frequency)
- [x] Job execution: scrape → filter → deduplicate → email
- [x] Retry on failure (max 3 attempts)
- [x] Dashboard for admin monitoring

---

## Non-Functional Requirements

- Rate-limited scraping to avoid IP blocks
- JWT token expiry: 15 min access, 7 day refresh
- Password hashing with bcrypt/Argon2
- Input validation on all endpoints
- CORS configured for Angular frontend
- Structured logging (Serilog)
- Health check endpoint
- Docker support (docker-compose with PostgreSQL)

---

## Database Schema

### Users
| Column | Type | Notes |
|--------|------|-------|
| Id | UUID | PK |
| Email | varchar(256) | Unique, indexed |
| PasswordHash | varchar(512) | |
| FullName | varchar(100) | |
| IsEmailVerified | bool | Default false |
| CreatedAt | timestamp | |
| UpdatedAt | timestamp | |

### RefreshTokens
| Column | Type | Notes |
|--------|------|-------|
| Id | UUID | PK |
| UserId | UUID | FK → Users |
| Token | varchar(512) | Indexed |
| ExpiresAt | timestamp | |
| CreatedAt | timestamp | |
| RevokedAt | timestamp | Nullable |

### Categories
| Column | Type | Notes |
|--------|------|-------|
| Id | int | PK, auto |
| Name | varchar(100) | |
| Slug | varchar(50) | Unique, maps to topjobs FA param |
| DisplayOrder | int | |

### Filters
| Column | Type | Notes |
|--------|------|-------|
| Id | int | PK, auto |
| Name | varchar(100) | |
| Slug | varchar(50) | Unique |

### UserTriggers
| Column | Type | Notes |
|--------|------|-------|
| Id | UUID | PK |
| UserId | UUID | FK → Users |
| Name | varchar(100) | User-friendly label |
| CronExpression | varchar(50) | Hangfire cron |
| IsActive | bool | Default true |
| LastRunAt | timestamp | Nullable |
| NextRunAt | timestamp | Nullable |
| CreatedAt | timestamp | |
| UpdatedAt | timestamp | |

### TriggerCategories (Join Table)
| Column | Type | Notes |
|--------|------|-------|
| TriggerId | UUID | FK → UserTriggers |
| CategoryId | int | FK → Categories |

### TriggerFilters (Join Table)
| Column | Type | Notes |
|--------|------|-------|
| TriggerId | UUID | FK → UserTriggers |
| FilterId | int | FK → Filters |

### ScrapedJobs
| Column | Type | Notes |
|--------|------|-------|
| Id | UUID | PK |
| TriggerId | UUID | FK → UserTriggers |
| JobTitle | varchar(300) | |
| Company | varchar(200) | |
| JobUrl | varchar(500) | Indexed |
| ClosingDate | varchar(50) | |
| ScrapedAt | timestamp | |
| EmailSent | bool | Default false |
| EmailSentAt | timestamp | Nullable |

---

## API Endpoints

### Auth
| Method | Route | Description |
|--------|-------|-------------|
| POST | /api/auth/register | Register new user |
| POST | /api/auth/login | Login, returns JWT + refresh token |
| POST | /api/auth/refresh | Refresh access token |
| POST | /api/auth/forgot-password | Send password reset email |
| POST | /api/auth/reset-password | Reset password with token |

### Categories & Filters
| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/categories | List all categories |
| GET | /api/filters | List all filters |

### Triggers
| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/triggers | List user's triggers |
| GET | /api/triggers/{id} | Get trigger detail |
| POST | /api/triggers | Create trigger |
| PUT | /api/triggers/{id} | Update trigger |
| DELETE | /api/triggers/{id} | Delete trigger |
| PATCH | /api/triggers/{id}/toggle | Activate/deactivate |

### Jobs
| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/triggers/{id}/jobs | List scraped jobs for trigger |
| POST | /api/triggers/{id}/run | Manually run trigger now |

### User
| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/user/profile | Get profile |
| PUT | /api/user/profile | Update profile |

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| API | ASP.NET Core 8 Web API |
| Auth | ASP.NET Identity + JWT Bearer |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL (Npgsql) |
| Jobs | Hangfire + Hangfire.PostgreSql |
| Scraping | HtmlAgilityPack |
| Email | MailKit |
| Validation | FluentValidation |
| Mapping | Mapster |
| Logging | Serilog |
| CQRS | MediatR |
| Frontend | Angular 18 + Angular Material |

---

## Project Structure

```
TopJobsAlert/
├── src/
│   ├── TopJobsAlert.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Interfaces/
│   ├── TopJobsAlert.Application/
│   │   ├── Common/
│   │   ├── DTOs/
│   │   ├── Features/
│   │   │   ├── Auth/
│   │   │   ├── Triggers/
│   │   │   ├── Categories/
│   │   │   └── Jobs/
│   │   ├── Interfaces/
│   │   └── Validators/
│   ├── TopJobsAlert.Infrastructure/
│   │   ├── Data/
│   │   │   ├── Configurations/
│   │   │   ├── Migrations/
│   │   │   └── AppDbContext.cs
│   │   ├── Services/
│   │   │   ├── ScraperService.cs
│   │   │   ├── EmailService.cs
│   │   │   └── JobSchedulerService.cs
│   │   └── DependencyInjection.cs
│   └── TopJobsAlert.API/
│       ├── Controllers/
│       ├── Middleware/
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   ├── TopJobsAlert.UnitTests/
│   └── TopJobsAlert.IntegrationTests/
├── docker-compose.yml
├── TopJobsAlert.sln
└── IMPLEMENTATION.md
```

---

## Implementation Phases

| Phase | Deliverable | Status |
|-------|------------|--------|
| 1 | .NET solution scaffold + Domain entities | 🔄 |
| 2 | EF Core + PostgreSQL + Migrations | ⬜ |
| 3 | JWT Authentication (register/login/refresh) | ⬜ |
| 4 | Category & Filter seeding + CRUD endpoints | ⬜ |
| 5 | Trigger CRUD endpoints | ⬜ |
| 6 | Scraper service (HtmlAgilityPack) | ⬜ |
| 7 | Hangfire integration + trigger scheduling | ⬜ |
| 8 | Email service (MailKit) | ⬜ |
| 9 | Docker compose (API + PostgreSQL) | ⬜ |
| 10 | Angular frontend | ⬜ |

---

## TopJobs.lk Scraping Details

### Category URLs
Pattern: `https://www.topjobs.lk/applicant/vacancybyfunctionalarea.jsp?FA={SLUG}`

Known slugs:
- `SDQ` → IT-Software/DB/QA/Web/Graphics/GIS
- `HNS` → IT-Hardware/Networks/Systems
- `ACA` → Accounting/Auditing/Finance
- `BNK` → Banking & Financial Services
- `ENG` → Engineering
- `HRM` → Human Resources
- `MKT` → Marketing/Advertising/Sales
- `MFG` → Manufacturing/Operations
- `MED` → Healthcare/Medical
- `EDU` → Education/Training
- `LGL` → Legal
- `LOG` → Logistics/Transport
- `HTL` → Hotel/Restaurant/Tourism
- `MDA` → Media/Communication
- `CON` → Construction/Architecture
- `AGR` → Agriculture
- `CSR` → Customer Service
- `TOP` → Top Management
- `OTH` → Others

### Employer Type Filters
These are applied as page filters on the vacancy listing pages.

### Rate Limiting Strategy
- 5-10 seconds between requests
- Randomized delay
- User-Agent rotation pool
- Max 100 pages per trigger run
