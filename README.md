# ScaleCart — Multi-Vendor Marketplace (MVP)

A .NET 8 multi-vendor marketplace with clean layered architecture, suitable for portfolio and Upwork demos.

## Solution structure

```
ScaleCart/
├── ScaleCart.Models/        # Entities, DTOs, enums
├── ScaleCart.DataAccess/    # EF Core, DbContext, repositories, migrations
├── ScaleCart.Utilities/     # JWT helpers, shared settings
└── ScaleCart.Web/           # ASP.NET Core MVC + REST API
```

## Tech stack

| Layer | Technology |
|-------|------------|
| Web | ASP.NET Core 8 MVC + API controllers |
| ORM | Entity Framework Core 8 |
| Database | MySQL (Pomelo provider) |
| Auth | ASP.NET Identity + JWT + refresh tokens |
| Validation | FluentValidation |
| Mapping | AutoMapper |

## MVP modules (implemented foundation)

| Module | Status |
|--------|--------|
| Auth (register/login/refresh, roles) | API ready |
| Vendor (registration, approval, dashboard) | API ready |
| Products (CRUD, browse, search, filter) | API + MVC shop |
| Cart | API ready |
| Orders & checkout | API ready (COD + test payment) |
| Admin dashboard & vendor approval | API ready |
| Notifications | Entity + table (email later) |
| MVC storefront | Shop browse + details |

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL 8.x

### Database setup

1. Update connection strings in `ScaleCart.Web/appsettings.json` and `appsettings.Development.json`.
2. Apply migrations:

```bash
cd "d:\General Purpose Project\ScaleCart"
dotnet ef migrations add InitialCreate --project ScaleCart.DataAccess --startup-project ScaleCart.Web
dotnet ef database update --project ScaleCart.DataAccess --startup-project ScaleCart.Web
```

3. Run the app (seed creates roles, admin user, and sample categories):

```bash
dotnet run --project ScaleCart.Web
```

**Default admin:** `admin@scalecart.com` / `Admin@12345`

### Hosted deployment (siteasp.net / site69663)

Create all tables on the server with SQL (recommended for first deploy or fixing a broken DB):

1. Open **MySQL / phpMyAdmin** for database `db52704`.
2. Run **`scripts/setup-hosted-database.sql`** (drops old tables, then creates the full schema + migration history).
   - Or run in two steps: `reset-hosted-database.sql` then `create-scalecart-schema-fresh.sql`.
3. **Publish** or restart the site. The app skips pending migrations and only runs seed data (admin, categories, currencies, etc.).

| Script | Purpose |
|--------|---------|
| `setup-hosted-database.sql` | One-shot: reset + create everything |
| `reset-hosted-database.sql` | Drop all ScaleCart tables only |
| `create-scalecart-schema-fresh.sql` | Create all tables on an empty database |
| `create-scalecart-schema.sql` | Idempotent version (safe to re-run; uses stored procedures) |
| `repair-missing-addresses.sql` | Add `Addresses` table if checkout/addresses pages fail with “table doesn't exist” |
| `test-role-flows.ps1` | Smoke-test Admin, Customer, and Vendor login and key pages |

Regenerate SQL after model changes:

```bash
dotnet ef migrations script 0 -o scripts/create-scalecart-schema-fresh.sql --project ScaleCart.DataAccess --startup-project ScaleCart.Web
```

Role smoke tests (app must be running on Development + local MySQL):

```powershell
powershell -File scripts/test-role-flows.ps1 -BaseUrl http://localhost:5257
```

### API documentation

In Development: [https://localhost:5001/swagger](https://localhost:5001/swagger)

### Key API routes

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/auth/register` | Register (Customer, Vendor, Admin) |
| POST | `/api/auth/login` | Login → JWT + refresh token |
| POST | `/api/auth/refresh` | Refresh access token |
| GET | `/api/products` | Browse/search products |
| POST | `/api/products` | Create product (Vendor/Admin) |
| GET | `/api/cart` | View cart (Customer, Bearer token) |
| POST | `/api/orders` | Place order |
| GET | `/api/vendors/dashboard` | Vendor analytics |
| GET | `/api/admin/dashboard` | Admin analytics |

## Recommended next steps (post-MVP scaffold)

1. MVC admin/vendor dashboards (Razor areas)
2. Product image upload to `wwwroot/uploads`
3. Address CRUD for customers
4. Database-backed notifications UI
5. Stripe/Razorpay payment providers
6. Email notifications (SendGrid/SMTP)

## Core database tables

`Users`, `Roles`, `Vendors`, `Categories`, `Products`, `ProductImages`, `CartItems`, `Orders`, `OrderItems`, `Payments`, `Addresses`, `RefreshTokens`, `Notifications`
