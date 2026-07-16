# TodoList — ASP.NET Core Web API (DDD + PostgreSQL)

A todo-list backend built with Domain-Driven Design layering, CQRS (MediatR),
Entity Framework Core, and PostgreSQL. Meant as a learning project.

## Architecture

Four projects, dependencies point **inward** (Clean Architecture):

```
Api  ──►  Application  ──►  Domain
  └──►  Infrastructure ──►  Application, Domain
```

| Project            | Responsibility |
|--------------------|----------------|
| **Domain**         | Entities, value objects, aggregate roots, domain events, repository interfaces. No dependencies on anything else. |
| **Application**    | Use cases as CQRS commands/queries + MediatR handlers, DTOs, abstractions (`IUnitOfWork`). |
| **Infrastructure** | EF Core `DbContext`, entity configurations, repository implementations, dispatches domain events. |
| **Api**            | Controllers, HTTP contracts, DI wiring, global exception handling, Swagger. |

### Key DDD building blocks

- `TodoItem` — aggregate root; all state changes go through methods that protect invariants (no public setters).
- `TodoTitle` — value object; validates itself (non-empty, max length).
- `TodoCreatedEvent` / `TodoCompletedEvent` — domain events raised by the aggregate, dispatched after a successful `SaveChanges`.
- `ITodoRepository` — declared in Domain, implemented in Infrastructure (Dependency Inversion).

## Running it

### 1. Start PostgreSQL

```bash
docker compose up -d
```

Connection string lives in `src/TodoList.Api/appsettings.json` (`ConnectionStrings:Postgres`).

### 2. Run the API

```bash
dotnet run --project src/TodoList.Api
```

On startup in Development, pending EF migrations are applied automatically.
Swagger UI: `https://localhost:<port>/swagger` (port shown in console output).

### Migrations (manual)

```bash
# needs the EF tool once: dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> --project src/TodoList.Infrastructure --startup-project src/TodoList.Api --output-dir Persistence/Migrations
dotnet ef database update --project src/TodoList.Infrastructure --startup-project src/TodoList.Api
```

## API

Base path: `/api/todos`

| Method | Route                        | Body                              | Description        |
|--------|------------------------------|-----------------------------------|--------------------|
| GET    | `/api/todos`                 | —                                 | List all todos     |
| GET    | `/api/todos/{id}`            | —                                 | Get one            |
| POST   | `/api/todos`                 | `{ title, description?, priority, dueDate? }` | Create |
| PUT    | `/api/todos/{id}`            | `{ title, description?, priority, dueDate? }` | Update fields |
| PATCH  | `/api/todos/{id}/completion` | `{ isCompleted }`                 | Complete / reopen  |
| DELETE | `/api/todos/{id}`            | —                                 | Delete             |

`priority`: `0` = Low, `1` = Medium, `2` = High. `dueDate`: `YYYY-MM-DD`.

Errors return RFC 7807 `ProblemDetails` (400 for invalid domain input, 404 when not found).

## Front-end

CORS is pre-allowed for `http://localhost:5173` (Vite) and `http://localhost:3000`.
