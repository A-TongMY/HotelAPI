# StayEase — Hotel Booking API

ASP.NET Core 8 Web API for the StayEase hotel booking system.

## Tech stack
- **ASP.NET Core 8** — controllers, minimal hosting
- **EF Core 8 + Npgsql** — PostgreSQL via Supabase
- **Supabase JWT (HS256)** — bearer token validation
- **Scalar** — interactive API docs at `/scalar/v1`
- **Docker** — containerised for Render deployment

---

## Project structure

```
HotelBooking.Api/
├── Dockerfile                  ← Multi-stage build (SDK → ASP.NET runtime)
├── .dockerignore
├── render.yaml                 ← Render IaC config
├── Program.cs                  ← App bootstrap: EF Core, JWT, CORS, Scalar, DI
├── appsettings.json
│
├── Entities/                   ← EF Core domain models
│   ├── Room.cs
│   ├── RoomType.cs
│   ├── Reservation.cs
│   └── Guest.cs
│
├── Data/
│   └── AppDbContext.cs         ← DbContext, model config, seed data
│
├── DTOs/                       ← Request / response shapes (never expose entities)
│   ├── RoomDtos.cs
│   ├── ReservationDtos.cs
│   └── GuestDtos.cs
│
├── Services/                   ← Business logic (interfaces + implementations)
│   ├── RoomsService.cs
│   ├── ReservationsService.cs
│   └── GuestsService.cs
│
├── Controllers/                ← Thin HTTP layer
│   ├── RoomsController.cs
│   ├── RoomTypesController.cs
│   ├── ReservationsController.cs
│   └── GuestsController.cs
│
├── Auth/
│   └── SupabaseClaimsTransformation.cs  ← Maps user_metadata.role → ClaimTypes.Role
│
└── Extensions/
    └── ClaimsPrincipalExtensions.cs     ← GetUserId(), IsStaff() helpers
```

---

## Local development (without Docker)

### 1. Fill in appsettings.Development.json

From your Supabase project dashboard:

| Setting | Where to find it |
|---------|-----------------|
| Connection string | Project Settings → Database → URI (use connection pooler for production) |
| JWT Secret | Project Settings → API → JWT Settings → JWT Secret |

### 2. Install EF Core CLI (once)
```bash
dotnet tool install --global dotnet-ef
```

### 3. Create and apply migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```
This creates all tables and seeds 3 room types + 5 sample rooms automatically.

### 4. Run
```bash
dotnet run
# API      → http://localhost:5000
# Docs     → http://localhost:5000/scalar/v1
# Health   → http://localhost:5000/health
```

---

## Local development with Docker

```bash
# Build the image
docker build -t hotel-booking-api .

# Run with your Supabase credentials
docker run -p 8080:8080 \
  -e ConnectionStrings__Default="Host=db.xxx.supabase.co;..." \
  -e Supabase__JwtSecret="your-secret" \
  -e Cors__AllowedOrigins__0="http://localhost:4200" \
  hotel-booking-api

# API  → http://localhost:8080
# Docs → http://localhost:8080/scalar/v1
```

---

## Deploy to Render

### Option A — render.yaml (recommended)

1. Push the repo to GitHub
2. Go to [render.com](https://render.com) → New → Blueprint
3. Connect your GitHub repo — Render detects `render.yaml` automatically
4. Click **Apply** and then set the secret environment variables in the dashboard:

| Key | Value |
|-----|-------|
| `ConnectionStrings__Default` | Supabase connection string (pooler mode) |
| `Supabase__JwtSecret` | From Supabase → Project Settings → API |
| `Cors__AllowedOrigins__0` | Your Vercel app URL e.g. `https://your-app.vercel.app` |

### Option B — manual web service

1. Render dashboard → **New → Web Service**
2. Connect your GitHub repo
3. Set **Runtime** to **Docker**
4. Set **Dockerfile path** to `./Dockerfile`
5. Set **Health check path** to `/health`
6. Add the same environment variables from the table above
7. Click **Create Web Service**

> **Note:** Render's free tier spins down after 15 minutes of inactivity. Use the Starter plan ($7/mo) for a presentation that needs to stay awake.

### Migrations on Render

Migrations run automatically on every startup via `db.Database.Migrate()` in `Program.cs` — no manual step needed after the first deploy.

---

## Auth flow

```
Angular  ──login──▶  Supabase  ──JWT──▶  Angular
Angular  ──request with Bearer <JWT>──▶  API
API      ──validates HS256 signature with Supabase JWT secret
API      ──SupabaseClaimsTransformation reads user_metadata.role
API      ──[Authorize(Roles="staff")] enforced per endpoint
```

### Promoting a user to staff

Run this in the Supabase SQL editor after the user has registered:

```sql
UPDATE auth.users
SET raw_user_meta_data = raw_user_meta_data || '{"role": "staff"}'::jsonb
WHERE email = 'staff@yourhotel.com';
```

---

## API endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/rooms` | Public | List all rooms |
| GET | `/api/rooms/available` | Public | Rooms free for given dates |
| GET | `/api/rooms/{id}` | Public | Single room detail |
| POST | `/api/rooms` | Staff | Create room |
| PUT | `/api/rooms/{id}` | Staff | Update room |
| DELETE | `/api/rooms/{id}` | Staff | Delete room |
| GET | `/api/room-types` | Public | List room types |
| GET | `/api/reservations` | Staff | All reservations |
| GET | `/api/reservations/my` | Auth | Caller's reservations |
| GET | `/api/reservations/{id}` | Auth | Single reservation |
| POST | `/api/reservations` | Auth | Create reservation |
| PATCH | `/api/reservations/{id}/cancel` | Auth | Cancel reservation |
| PATCH | `/api/reservations/{id}/check-in` | Staff | Check guest in |
| PATCH | `/api/reservations/{id}/check-out` | Staff | Check guest out |
| PUT | `/api/reservations/{id}` | Staff | Update reservation |
| GET | `/api/guests` | Staff | All guest profiles |
| GET | `/api/guests/me` | Auth | Own profile (auto-creates on first call) |
| PUT | `/api/guests/me` | Auth | Update own profile |
| GET | `/health` | Public | Health check (used by Render) |
