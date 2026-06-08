# Restaurant Review Platform

## Tech Stack
- **Backend**: .NET 8 Web API + Entity Framework Core + SQL Server + JWT Auth
- **Frontend**: Angular 17 + PrimeNG 17 + PrimeFlex

## Prerequisites
- .NET 8 SDK
- Node.js 18+ and npm
- SQL Server (or SQL Server Express / LocalDB)
- Angular CLI 17: `npm install -g @angular/cli@17`

## Backend Setup

1. Navigate to `backend/RestaurantReview.API`
2. Update `appsettings.json` — set your SQL Server connection string under `ConnectionStrings:DefaultConnection`
3. Apply EF Core migrations:
   ```bash
   dotnet ef database update
   ```
4. Run the API:
   ```bash
   dotnet run
   ```
   - API: `https://localhost:7001` / `http://localhost:5001`
   - Swagger UI: `https://localhost:7001/swagger`

## Frontend Setup

1. Navigate to `frontend/restaurant-review-app`
2. Install dependencies:
   ```bash
   npm install
   ```
3. Start the dev server:
   ```bash
   ng serve
   ```
   - App: `http://localhost:4200`

## Features

### Reviewer Role
- Browse all restaurants with infinite scroll
- Filter by cuisine type
- Sorted by average rating (best to worst)
- View restaurant details and reviews
- Submit a review (one per restaurant)

### Owner Role
- Dashboard showing all owned restaurants
- Create, edit, delete own restaurants
- Each restaurant has title, image, location, description, cuisines

## Seed Data
On first startup the database is seeded with common cuisine types (Italian, Chinese, Japanese, etc.).

## Loom Video Link
https://www.loom.com/share/22b9775690bc4a5fa476fe26aaf8c5e7
