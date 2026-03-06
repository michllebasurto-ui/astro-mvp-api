# astro-mvp-api

REST API backend for the multi-tenant landing pages system, built with **ASP.NET Core 8** and **SQLite** (local development).

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    astro-mvp-multitenant                     │
│              (Astro 5 SSR — Landing Pages)                   │
│                  http://localhost:4321                        │
└───────────────────────┬─────────────────────────────────────┘
                        │ GET /api/tenants/{slug}/export
                        ▼
┌─────────────────────────────────────────────────────────────┐
│                     astro-mvp-api (THIS)                     │
│              (ASP.NET Core 8 REST API)                       │
│                  http://localhost:5000                        │
│                  Swagger: /swagger                           │
└───────────────────────┬─────────────────────────────────────┘
                        │ EF Core
                        ▼
                  ┌─────────────┐
                  │   SQLite    │
                  │ astromvp.db │
                  └─────────────┘
                        ▲
                        │ REST API
┌─────────────────────────────────────────────────────────────┐
│                    astro-mvp-editor                          │
│              (React Dashboard/Editor)                        │
│                  http://localhost:3000                        │
└─────────────────────────────────────────────────────────────┘
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

### 1. Clone and navigate to the project

```bash
cd AstroMvp.Api
```

### 2. Run the API

```bash
dotnet run
```

The API will start at `http://localhost:5000`. The database will be created automatically with seed data on first run.

### 3. Open Swagger UI

Navigate to: `http://localhost:5000/swagger`

## Default Credentials

| Field    | Value                 |
|----------|-----------------------|
| Email    | admin@astromvp.com    |
| Password | Admin123!             |

## Migrations

Migrations are applied automatically on startup. To manually apply or create migrations:

```bash
# Apply existing migrations
dotnet ef database update

# Create a new migration
dotnet ef migrations add <MigrationName>

# Remove last migration
dotnet ef migrations remove
```

## API Documentation

### Auth

| Method | Endpoint         | Auth | Description                          |
|--------|------------------|------|--------------------------------------|
| POST   | /api/auth/login  | No   | Login, returns JWT token             |
| GET    | /api/auth/me     | Yes  | Get current authenticated user info  |

### Tenants

| Method | Endpoint                               | Auth | Description                          |
|--------|----------------------------------------|------|--------------------------------------|
| GET    | /api/tenants                           | No   | List tenants (pagination/search)     |
| GET    | /api/tenants/{slug}                    | No   | Get tenant by slug (includes pages)  |
| GET    | /api/tenants/by-subdomain/{subdomain}  | No   | Get tenant by subdomain              |
| POST   | /api/tenants                           | Yes  | Create tenant                        |
| PUT    | /api/tenants/{slug}                    | Yes  | Update tenant                        |
| DELETE | /api/tenants/{slug}                    | Yes  | Soft delete tenant                   |
| GET    | /api/tenants/{slug}/export             | No   | Export tenant as JSON                |

### Pages

| Method | Endpoint                                      | Auth | Description              |
|--------|-----------------------------------------------|------|--------------------------|
| GET    | /api/tenants/{slug}/pages                     | No   | List pages for tenant    |
| GET    | /api/tenants/{slug}/pages/{path}              | No   | Get page by path         |
| POST   | /api/tenants/{slug}/pages                     | Yes  | Create page              |
| PUT    | /api/tenants/{slug}/pages/{pageId}            | Yes  | Update page              |
| DELETE | /api/tenants/{slug}/pages/{pageId}            | Yes  | Delete page              |

### Templates

| Method | Endpoint               | Auth | Description               |
|--------|------------------------|------|---------------------------|
| GET    | /api/templates         | No   | List all templates        |
| GET    | /api/templates/{path}  | No   | Get template by path      |

## Seed Data

The database is pre-populated with:

### Tenants
- **la-bella-italia** — Restaurante Elegante template
- **burger-house** — Restaurante Casual template
- **cp-martinez** — Contador Profesional template
- **tacos-don-pepe** — Custom template

### Templates
- `restaurantes/template-elegante` — Restaurante Elegante
- `restaurantes/template-casual` — Restaurante Casual
- `contadores/template-profesional` — Contador Profesional
- `customs/tacos-don-pepe` — Tacos Don Pepe (Custom)

## Tenant Export Format

The `GET /api/tenants/{slug}/export` endpoint returns JSON in the same format as the tenant files in `astro-mvp-multitenant`:

```json
{
  "slug": "la-bella-italia",
  "subdomain": "labellaitalia",
  "templatePath": "restaurantes/template-elegante",
  "config": {
    "brandName": "La Bella Italia",
    "logo": "/logos/la-bella-italia.png",
    "primaryColor": "#8b0000",
    "whatsapp": "+521234567890",
    "navbarLinks": [{ "label": "Inicio", "href": "/" }],
    "footerText": "...",
    "footerLinks": []
  },
  "pages": [
    {
      "path": "/",
      "component": "Home",
      "meta": { "title": "...", "description": "..." },
      "content": { ... }
    }
  ]
}
```

## Environment Variables

Copy `.env.example` to configure the application:

| Variable                 | Description                    | Default                                       |
|--------------------------|--------------------------------|-----------------------------------------------|
| JWT_SECRET               | JWT signing secret (min 32 ch) | super-secret-key-for-local-dev-minimum-32-chars!! |
| JWT_ISSUER               | JWT issuer                     | astro-mvp-api                                 |
| JWT_AUDIENCE             | JWT audience                   | astro-mvp-editor                              |
| JWT_EXPIRATION_HOURS     | Token expiration in hours      | 24                                            |
| CONNECTION_STRING        | SQLite connection string       | Data Source=astromvp.db                       |
| CORS_ALLOWED_ORIGINS     | Comma-separated allowed origins | http://localhost:3000,...                    |

## Project Structure

```
AstroMvp.Api/
├── Controllers/          # API endpoints
│   ├── AuthController.cs
│   ├── TenantsController.cs
│   ├── TemplatesController.cs
│   └── PagesController.cs
├── Models/               # Entity models
│   ├── Tenant.cs
│   ├── Page.cs
│   ├── Template.cs
│   ├── User.cs
│   ├── NavLink.cs
│   ├── TenantConfig.cs
│   └── PageMeta.cs
├── DTOs/                 # Data Transfer Objects
│   ├── TenantDto.cs / TenantCreateDto.cs / TenantUpdateDto.cs
│   ├── PageDto.cs / PageCreateDto.cs / PageUpdateDto.cs
│   ├── TemplateDto.cs
│   ├── LoginDto.cs / LoginResponseDto.cs
├── Data/                 # Database layer
│   ├── AppDbContext.cs
│   └── SeedData.cs
├── Services/             # Business logic
│   ├── ITenantService.cs / TenantService.cs
│   ├── ITemplateService.cs / TemplateService.cs
│   ├── IPageService.cs / PageService.cs
│   └── IAuthService.cs / AuthService.cs
├── Middleware/
│   └── ExceptionMiddleware.cs
├── Extensions/
│   └── ServiceCollectionExtensions.cs
├── Migrations/           # EF Core migrations
└── Program.cs
```

## Connecting to Other Repos

### astro-mvp-multitenant (Astro 5)
Instead of reading from local JSON files, the Astro project can fetch tenant data from this API:
```
GET http://localhost:5000/api/tenants/{slug}/export
```

### astro-mvp-editor (React)
The React editor uses JWT authentication to manage tenants and pages:
```
POST http://localhost:5000/api/auth/login  → get JWT token
GET/POST/PUT/DELETE http://localhost:5000/api/tenants/*
GET/POST/PUT/DELETE http://localhost:5000/api/tenants/{slug}/pages/*
```
