# WanderWise

WanderWise is a travel discovery REST API built with **C#, ASP.NET Core Web API, Entity Framework Core, and PostgreSQL**. It is a learning and portfolio project focused on backend development, layered architecture, asynchronous programming, persistence, and automated testing.

## Current Features

- Retrieve all places.
- Retrieve a place by its ID.
- Create a place.
- Delete a place.
- Validate create requests using Data Annotations.
- Return appropriate HTTP status codes, including 200, 201, 204, 400, and 404.
- Separate controller, service, and repository responsibilities.
- Use asynchronous repository and service methods.
- Persist application data in PostgreSQL through Entity Framework Core.
- Manage database schema changes with EF Core migrations.
- Unit test the service layer with xUnit and Moq.

## Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API (.NET 10)
- **ORM:** Entity Framework Core
- **Database:** PostgreSQL
- **Database provider:** Npgsql
- **Local database environment:** Docker Compose
- **API documentation:** Swagger / OpenAPI
- **Testing:** xUnit and Moq
- **Architecture:** Controller-Service-Repository pattern
- **Dependency injection:** Built-in ASP.NET Core Dependency Injection

## Architecture

The API uses a layered architecture:

```text
HTTP Request
    |
    v
PlacesController
    |
    v
IPlaceService
    |
    v
PlacesService
    |
    v
IPlaceRepository
    |
    +-------------------------+
    |                         |
    v                         v
PlaceRepository        InMemoryRepository
    |                         |
    v                         v
ApplicationDbContext    In-memory List<Place>
    |
    v
PostgreSQL
```

The application registers `PlaceRepository` as the active repository. `InMemoryRepository` is retained as an alternative implementation of the same repository contract.

### Layer Responsibilities

- **Controllers:** Handle HTTP requests, map request DTOs to models, and return HTTP responses.
- **Services:** Coordinate application operations and contain business logic.
- **Repositories:** Abstract data access behind `IPlaceRepository`.
- **Data:** Contains `ApplicationDbContext`, which configures EF Core access to the database.
- **DTOs:** Define API request contracts and validation rules.
- **Models:** Represent application entities.
- **Interfaces:** Define service and repository contracts so implementations can be substituted without changing their consumers.

## Project Structure

```text
WanderWise/
├── WanderWise/
│   ├── Controllers/
│   │   └── PlacesController.cs
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   ├── DTO/
│   │   └── CreatePlaceRequest.cs
│   ├── Interfaces/
│   │   ├── IPlaceRepository.cs
│   │   └── IPlaceService.cs
│   ├── Migrations/
│   ├── Models/
│   │   └── Place.cs
│   ├── Repositories/
│   │   ├── InMemoryRepository.cs
│   │   └── PlaceRepository.cs
│   ├── Services/
│   │   └── PlacesService.cs
│   ├── Program.cs
│   └── appsettings.json
├── WanderWise.Tests/
│   └── Services/
│       └── PlacesServiceTests.cs
├── docker-compose.yml
├── .gitignore
├── WanderWise.slnx
└── README.md
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker Desktop with Docker Compose
- Git

### 1. Clone the repository

```bash
git clone https://github.com/annrp/WanderWise.git
cd WanderWise
```

### 2. Configure the PostgreSQL password

The root `.env` file is used by Docker Compose and must not be committed. Create it in the repository root:

```text
POSTGRES_PASSWORD=your_local_development_password
```

Keep the password private. Ensure `.env` is listed in `.gitignore`.

### 3. Start PostgreSQL

From the repository root, run:

```bash
docker compose up -d
```

This starts PostgreSQL in a Docker container and persists database files in a named Docker volume.

### 4. Configure the API connection string

Configure the `ConnectionStrings:DefaultConnection` setting for the API project with the PostgreSQL host, port, database name, username, and the same password used by Docker Compose.

For local development, use .NET User Secrets rather than committing a database password:

```bash
dotnet user-secrets init --project WanderWise
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=wanderwise;Username=wanderwise;Password=your_local_development_password" --project WanderWise
```

### 5. Apply database migrations

From the repository root:

```bash
dotnet ef database update --project WanderWise --startup-project WanderWise
```

If the EF Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
```

### 6. Run the API

```bash
dotnet run --project WanderWise
```

Open the Swagger URL printed in the console to explore and test the endpoints.

## API Endpoints

Base route: `/api/Places`

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Places` | Retrieve all places |
| GET | `/api/Places/{id}` | Retrieve a place by ID |
| POST | `/api/Places` | Create a place |
| DELETE | `/api/Places/{id}` | Delete a place |

### Example: Create a Place

**POST** `/api/Places`

Request body:

```json
{
  "name": "Fort Kochi",
  "description": "A historic coastal destination in Kerala",
  "category": "Historical",
  "city": "Kochi"
}
```

A successful request returns `201 Created`, including the created place and its generated ID.

### HTTP Response Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | Resource created successfully |
| 204 No Content | Resource deleted successfully |
| 400 Bad Request | Request validation failed |
| 404 Not Found | Requested resource does not exist |

## Running Tests

Run the test suite from the repository root:

```bash
dotnet test
```

The current unit tests use **xUnit** and **Moq** to test `PlacesService` independently from the data store by mocking `IPlaceRepository`.

## Key Concepts Practised

- C# and object-oriented programming.
- Interfaces, abstraction, and dependency inversion.
- Dependency injection and constructor injection.
- Separation of concerns and layered architecture.
- Repository and service patterns.
- REST API design, routing, and HTTP status codes.
- DTOs and request validation.
- Asynchronous programming with `Task`, `async`, and `await`.
- Entity Framework Core and PostgreSQL persistence.
- Database migrations.
- Unit testing with xUnit and Moq.
- Docker Compose for local database development.

## Roadmap

Planned improvements include:

- [ ] Add update endpoints (PUT/PATCH).
- [ ] Add integration tests against PostgreSQL.
- [ ] Improve structured logging and exception handling.
- [ ] Add authentication and authorization.
- [ ] Add CI/CD automation.
- [ ] Explore AWS deployment.

## Project Status

**In development.** WanderWise is being developed incrementally as a practical backend engineering portfolio project.
