# Navy Asset Manager MVP

A comprehensive asset tracking system for Navy equipment, featuring location tracking, status management, and a dashboard for quick insights.

## Technology Stack

- **Backend**: ASP.NET Core 8, Entity Framework Core, Npgsql (PostgreSQL)
- **Frontend**: React 18, Vite, TanStack Query, shadcn/ui, Recharts, TailwindCSS
- **Proxy**: Node.js, Express, http-proxy-middleware
- **Database**: PostgreSQL

## Features

- **Dashboard**: View total assets, status breakdown (Operational, Under Maintenance, Decommissioned), charts by category and location
- **Asset Management**: Add, edit, view, and delete equipment records
- **Location Tracking**: Manage facility locations and track where equipment is stored
- **User Management**: View personnel with assigned assets
- **Status History**: Track changes to asset status over time

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL 14+](https://www.postgresql.org/download/)

## Quick Start

### 1. Database Setup

Create a PostgreSQL database:

```sql
CREATE DATABASE NavyAssetManager;
```

Update the connection string in `backend/NavyAssetManager.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=NavyAssetManager;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

### 2. Backend Setup

```bash
cd backend/NavyAssetManager.Api
dotnet restore
dotnet run
```

The API will be available at `http://localhost:5000` with Swagger UI at `http://localhost:5000/swagger`.

### 3. Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

The frontend will be available at `http://localhost:3000`.

### 4. (Optional) Proxy Server for Production

```bash
cd proxy
npm install
npm start
```

## Project Structure

```
Navy Asset manager mvp 1/
├── backend/
│   └── NavyAssetManager.Api/
│       ├── Controllers/       # API endpoints
│       ├── Data/              # DbContext and migrations
│       ├── DTOs/              # Data transfer objects
│       ├── Models/            # Entity models
│       └── Program.cs         # App configuration
├── frontend/
│   ├── src/
│   │   ├── components/        # Reusable UI components
│   │   ├── pages/             # Page components
│   │   ├── lib/               # API client and utilities
│   │   └── App.tsx            # Main app with routing
│   └── package.json
├── proxy/
│   ├── server.js              # Express proxy server
│   └── package.json
└── README.md
```

## API Endpoints

### Assets
- `GET /api/assets` - Get all assets (with optional filters: search, status, locationId, category)
- `GET /api/assets/{id}` - Get asset by ID
- `GET /api/assets/{id}/history` - Get status history for an asset
- `POST /api/assets` - Create new asset
- `PUT /api/assets/{id}` - Update asset
- `DELETE /api/assets/{id}` - Delete asset
- `GET /api/assets/categories` - Get all categories

### Locations
- `GET /api/locations` - Get all locations
- `GET /api/locations/{id}` - Get location by ID
- `POST /api/locations` - Create new location
- `PUT /api/locations/{id}` - Update location
- `DELETE /api/locations/{id}` - Delete location

### Users
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID

### Dashboard
- `GET /api/dashboard` - Get dashboard statistics

## Sample Data

The application is pre-seeded with:
- 8 locations (warehouses, communication centers, etc.)
- 5 users (personnel from various departments)
- 25 assets (radios, navigation equipment, medical devices, etc.)

## Database Schema

### Assets
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| Name | string | Asset name |
| SerialNumber | string | Unique serial number |
| Status | string | Operational/Under Maintenance/Decommissioned |
| LocationId | int? | Foreign key to Locations |
| AssignedUserId | int? | Foreign key to Users |
| Category | string? | Asset category |
| Description | string? | Asset description |

### Locations
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| Name | string | Location name |
| Building | string? | Building identifier |
| Room | string? | Room number |

### Users
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| Username | string | Unique username |
| Password | string | Hashed password |
| Email | string | Unique email |
| FullName | string? | Display name |
| Department | string? | Department name |

### StatusHistory
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| AssetId | int | Foreign key to Assets |
| OldStatus | string | Previous status |
| NewStatus | string | New status |
| ChangedDate | DateTime | When the change occurred |
| Notes | string? | Optional notes |

## Development Notes

- The frontend uses Vite's proxy for development, routing `/api` requests to the backend
- Status changes are automatically logged in the StatusHistory table
- Serial numbers must be unique across all assets
- Deleting a location sets LocationId to null for associated assets

## License

Internal use only - Navy Asset Management System
