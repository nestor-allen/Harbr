# Harbr

A multi-tenant project management platform.

## Overview

Harbr allows multiple companies to sign up and manage their projects and tasks using a Kanban board. Each company's data is completely isolated from other companies using EF Core global query filters.

## Tech Stack

### Backend
| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| Language | C# |
| Architecture | Clean Architecture + CQRS |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| Auth | ASP.NET Identity + JWT |
| Mediator | MediatR |
| Validation | FluentValidation |
| Caching | Redis |
| Email | Resend |
| Testing | xUnit + Moq + Testcontainers |
| Containerization | Docker |

### Frontend

| Layer | Technology |
|---|---|
| Framework | React |
| Language | TypeScript |
| Build Tool | Vite |
| Styling | Tailwind CSS |
| UI Components | shadcn/ui |
| Client State | Zustand |
| Server State & HTTP | TanStack Query + Axios |
| Forms & Validation | React Hook Form + Zod |
| Drag & Drop | dnd-kit |
| Code Quality | ESLint + Prettier |



## Architecture

The project follows Clean Architecture with four layers:

- Harbr.Domain &mdash; entities and enums, zero dependencies
- Harbr.Application &mdash; CQRS handlers, interfaces, validators
- Harbr.Infrastructure &mdash; EF Core, Identity, JWT, Redis, Resend
- Harbr.API &mdash; controllers, middleware, configuration


Dependencies only point inward: API -> Application -> Domain. Infrastructure implements interfaces defined in Application.

### Key Patterns

- **CQRS with MediatR** — every feature is a Command (write) or Query (read). Controllers contain zero business logic as they just call `_mediator.Send()`.

- **Multi-tenancy** — EF Core global query filters automatically append `WHERE TenantId = @currentTenant` to every query.

- **Pipeline behaviors** — FluentValidation runs automatically before every handler via a MediatR pipeline behaviour. Any invalid requests never reach the business logic.

## Features

### Auth & Tenants
- Company registration with isolated tenant workspace
- JWT authentication with tenant ID embedded in claims
- Tenant resolution middleware reads tenant from JWT on every request
- Invite users by email via Resend with tokenized invite links
- Accept invite flow creates user account and associates with tenant
- Password reset via email with short-lived tokens
- Role-based authorization (Owner, Admin, Member)

### Projects
- Full CRUD for projects scoped to current tenant
- Soft delete — projects are never physically removed
- Task counts per project broken down by status

### Tasks
- Full CRUD for tasks scoped to current tenant and project
- Assign tasks to team members
- Update task status (Todo, InProgress, Done)
- Filter tasks by status, priority, and assignee
- Dashboard endpoint returning all tasks assigned to current user with overdue flagging

### Infrastructure
- Global exception middleware returning consistent ProblemDetails responses
- Request logging middleware logging method, path, status code, and response time
- Redis caching for tenant lookups with 10-minute TTL
- Integration tests proving cross-tenant data isolation using Testcontainers

## Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL
- Redis
- Docker (optional)
- Node.js (v20+)

### Configuration
- Create a Resend account and store the API key:
```bash
cd backend/src/Harbr.API
dotnet user-secrets init
dotnet user-secrets set "Email:Resend:ApiKey" "re_your_resend_api_key"
```
- Create a .env file in the frontend directory::
```env
VITE_API_URL=http://localhost:5266
```

### Run Locally

```bash
# Start PostgreSQL and Redis
sudo service postgresql start
sudo service redis-server start

# --- for backend ---
cd backend

# Run migrations
dotnet ef database update --project src/Harbr.Infrastructure --startup-project src/Harbr.API

# Start the API
dotnet run --project src/Harbr.API

# --- for frontend ---
cd frontend

# Install dependencies
npm install

# Run app
npm run dev
```

### API Documentation

Once running, visit:

http://localhost:5266/scalar/v1



## API Endpoints

### Auth
| Method | Endpoint | Description |
|---|---|---|
| POST | /api/auth/register-tenant | Register a new company |
| POST | /api/auth/login | Login and get JWT |
| GET | /api/auth/me | Get current user info |
| POST | /api/auth/forgot-password | Request password reset |
| POST | /api/auth/reset-password | Reset password with token |

### Users
| Method | Endpoint | Description |
|---|---|---|
| GET | /api/users | Return all users in the current tenant
| POST | /api/users/invite | Invite a user by email |
| POST | /api/users/accept-invite | Accept invite and create account |
| PATCH | /api/users/{id}/role | Update a user's role |

### Projects
| Method | Endpoint | Description |
|---|---|---|
| GET | /api/projects | List all projects |
| POST | /api/projects | Create a project |
| PUT | /api/projects/{id} | Update a project |
| DELETE | /api/projects/{id} | Soft delete a project |

### Tasks
| Method | Endpoint | Description |
|---|---|---|
| GET | /api/projects/{id}/tasks | List tasks in a project |
| POST | /api/projects/{id}/tasks | Create a task |
| PUT | /api/projects/{id}/tasks/{taskId} | Update a task |
| DELETE | /api/projects/{id}/tasks/{taskId} | Soft delete a task |
| PATCH | /api/tasks/{id}/assign | Assign a task |
| PATCH | /api/tasks/{id}/status | Update task status |
| GET | /api/tasks/mine | Get my assigned tasks |

## Testing

```bash
# Unit tests
dotnet test tests/Harbr.UnitTests/

# Integration tests (requires Docker)
dotnet test tests/Harbr.IntegrationTests/

# All tests
dotnet test
```

## Future Improvements

- Refresh token support for long-lived sessions
- Tenant deactivation with cascading soft delete
- WebSocket real-time updates via SignalR
- Tenant usage metrics and analytics

For SaaS:
- Subscription tiers with feature flags
- Stripe billing integration
