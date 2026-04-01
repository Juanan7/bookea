# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

### Backend
```bash
cd Bookea.Api
dotnet build                                        # build solution
dotnet run --project Bookea.Api/Bookea.Api.csproj   # run API (http://localhost:5000, https://localhost:5001)
dotnet test                                         # run tests
```
Swagger opens automatically at `https://localhost:5001/swagger` on startup.  
Migrations run automatically at startup — no manual steps needed.

### Frontend
```bash
cd Bookea.Frontend
NODE_ENV=development yarn install --registry https://registry.npmjs.org   # first time only
NODE_ENV=development yarn start    # dev server → http://localhost:4200
NODE_ENV=development yarn build    # production build
NODE_ENV=development yarn test     # Karma + Jasmine
```
`NODE_ENV=development` is required because `NODE_ENV=production` is set globally in this machine, which causes yarn to skip devDependencies.

## Architecture

### Backend — 4-project layered solution (`Bookea.Api/`)

```
Bookea.Api          → Controllers, DTOs, Middleware, Extensions (Program.cs entry point)
Bookea.Application  → Service implementations (business logic)
Bookea.Core         → Entities, Enums, IRepository/IService interfaces (no dependencies)
Bookea.Infrastructure → Repositories (Dapper), Migrations (DbUp), ExternalApis, EF Identity DbContext
```

Dependency direction: `Api → Application → Core ← Infrastructure`

**Data access split:** ASP.NET Identity uses EF Core (`BookeaIdentityDbContext`, schema `Bookea`). All application tables use **Dapper** via `IDbConnectionFactory` + `BaseRepository`. Never mix — Identity = EF, everything else = Dapper.

**Startup migration order:** `db.Database.EnsureCreated()` (Identity/EF) runs before `DatabaseMigrator.MigrateUp()` (DbUp) because application tables have FK to `Bookea.AspNetUsers`.

**DbUp scripts** live in `Bookea.Infrastructure/Migrations/` as embedded resources (`V001`–`V010`). Add new scripts as `V011__Description.sql` — DbUp tracks executed scripts and is idempotent.

**Service registration** is centralised in `Bookea.Api/Extensions/ServiceCollectionExtensions.cs` — four extension methods: `AddBookeaInfrastructure`, `AddBookeaApplication`, `AddBookeaIdentity`, `AddBookeaJwt`.

**User identity:** `ClaimsPrincipalExtensions.GetUserId()` reads `NameIdentifier` or `sub` claim from the JWT. Use this in controllers to get the current user ID.

### Frontend — Angular 19 standalone components (`Bookea.Frontend/src/app/`)

```
core/        → AuthService (BehaviorSubject), guards, interceptors, models
shared/      → Reusable components (BookCard, RatingStars, Spinner, UserAvatar, Pagination…), pipes
features/    → Lazy-loaded feature modules (auth, books, my-books, reviews, profile,
               challenges, badges, recommendations, stats)
```

**All components** use `standalone: true` with explicit `imports[]`. Never use NgModules.  
**Control flow** uses `@for`/`@if` blocks (Angular 17+), not `*ngFor`/`*ngIf` directives.  
**Route inputs** are enabled via `withComponentInputBinding()` — use `input.required<T>()` for route params.  
**Auth state** is a `BehaviorSubject<CurrentUser | null>` in `AuthService`. The getter is `auth.currentUser` (not a signal). The `CurrentUser` model uses `userId` (not `id`).

**RatingStarsComponent** binding: `[value]` and `(valueChange)` — not `rating`/`ratingChange`.  
**UserAvatarComponent** requires `[userId]` (required input). `[size]` is a number (pixels), not a string.

**i18n:** Source locale `en-US`, Spanish translation at `src/locale/messages.es.xlf`. Use `$localize` template tag in TS and `i18n="@@key"` in templates. Build Spanish locale with `ng build --configuration es`.

**API URL** is configured in `src/environments/environment.ts` → `https://localhost:5001/api`.
