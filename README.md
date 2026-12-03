# HabitTrackerApi

A minimal, clean habit tracking REST API built with **ASP.NET Core (.NET 10)**, **Entity Framework Core (SQLite)**, **OpenAPI + Scalar**, and **xUnit**.

## Tech Stack

- **.NET 10** (Minimal APIs & built-in DataAnnotations validation via `AddValidation()`)
- **Entity Framework Core 10** with **SQLite**
- **OpenAPI** + **Scalar** interactive API UI
- **xUnit** + **WebApplicationFactory** (Unit & Integration Tests)

## API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/habits` | List all habits with completion counts |
| `GET` | `/api/habits/{id}` | Get habit details with completion history |
| `POST` | `/api/habits` | Create a new habit |
| `PUT` | `/api/habits/{id}` | Update an existing habit |
| `DELETE` | `/api/habits/{id}` | Delete a habit (cascades completions) |
| `POST` | `/api/habits/{id}/completions` | Mark a habit as completed for a date |

## Getting Started

1. **Apply database migrations:**
   ```bash
   dotnet ef database update --project HabitTracker.Api
   ```

2. **Run the API:**
   ```bash
   cd HabitTracker.Api
   dotnet run --launch-profile https
   ```

3. **Open Scalar API UI:**
   - `https://localhost:7103/scalar/v1`

## Running Tests

```bash
dotnet test
```

## Project Structure

```text
HabitTrackerApi/
├── HabitTracker.Api/
│   ├── Contracts/      # Request & Response DTOs
│   ├── Data/           # AppDbContext & EF Core configuration
│   ├── Domain/         # Habit & HabitCompletion entities
│   ├── Endpoints/      # Minimal API route mappings
│   └── Migrations/     # EF Core SQLite migrations
└── HabitTracker.Tests/
    ├── HabitTests.cs           # Domain unit tests
    └── HabitEndpointsTests.cs  # Integration tests with isolated SQLite DB
```
