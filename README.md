# WanderWise

A travel discovery application built with **C# and ASP.NET Core Web API**. WanderWise is a backend-focused portfolio project for practising REST API development, layered architecture, dependency injection, and maintainable application design.

The project is being developed incrementally, starting with an API for managing places and travel destinations.

## Current Features

- Retrieve all places.
- Retrieve a place by ID.
- Create a place.
- Delete a place.
- Validate create requests using Data Annotations and automatic model validation.
- Return appropriate HTTP status codes, including `201 Created`, `204 No Content`, `400 Bad Request`, and `404 Not Found`.
- Use dependency injection and interfaces to reduce coupling between application layers.

## Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API
- **API documentation and testing:** Swagger / OpenAPI
- **Architecture:** Controller–Service–Repository pattern
- **Dependency injection:** Built-in ASP.NET Core DI container
- **Data storage:** In-memory repository

## Architecture

WanderWise uses a layered architecture to separate HTTP handling, application logic, and data access.

```text
             HTTP Request
                  |
                  v
        +---------------------+
        |  PlacesController  |
        +---------------------+
                  |
                  | depends on
                  v
        +---------------------+
        |    IPlaceService    |  <- contract
        +---------------------+
                  ^
                  | implemented by
        +---------------------+
        |    PlacesService    |
        +---------------------+
                  |
                  | depends on
                  v
        +---------------------+
        |  IPlaceRepository   |  <- contract
        +---------------------+
                  ^
                  | implemented by
        +--------------------------+
        | InMemoryPlaceRepository  |
        +--------------------------+
                  |
                  v
            In-memory data
```

### Layer Responsibilities

**Controllers**
- Handle incoming HTTP requests and route them to the appropriate operations.
- Call the service layer rather than accessing the repository directly.
- Return HTTP responses and status codes.

**Services**
- Coordinate application and business operations.
- Depend on repository interfaces rather than concrete repository classes.

**Repositories**
- Encapsulate data access operations.
- Currently store places in memory.
- Can be replaced with a database-backed implementation while keeping the service dependent on the repository contract.

**DTOs**
- Define the data accepted by API endpoints.
- Keep request contracts separate from the internal `Place` model.
- Apply request validation using Data Annotations.

**Interfaces**
- Define contracts for the service and repository layers.
- Allow implementations to be changed with minimal impact on their consumers.

## Project Structure

```text
WanderWise/
├── Controllers/
│   └── PlacesController.cs
├── DTO/
│   └── CreatePlaceRequest.cs
├── Interfaces/
│   ├── IPlaceRepository.cs
│   └── IPlaceService.cs
├── Models/
│   └── Place.cs
├── Repositories/
│   └── InMemoryPlaceRepository.cs
├── Services/
│   └── PlacesService.cs
├── Program.cs
└── appsettings.json
```

## Getting Started

### Prerequisites

- .NET SDK compatible with the target framework specified in the project file.
- Visual Studio or Visual Studio Code.
- Git.

### Run locally

1. Clone the repository:

   ```bash
   git clone https://github.com/annrp/WanderWise.git
   ```

2. Navigate to the API project directory (the directory containing the `.csproj` file):

   ```bash
   cd WanderWise/WanderWise
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open the Swagger URL shown in the application output, if Swagger is enabled in the current environment.

## API Reference

Base route: `/api/Places`

| HTTP method | Endpoint | Description |
|---|---|---|
| GET | `/api/Places` | Retrieve all places |
| GET | `/api/Places/{id}` | Retrieve a place by ID |
| POST | `/api/Places` | Create a place |
| DELETE | `/api/Places/{id}` | Delete a place |

### Create a place

**Request**

`POST /api/Places`

Content-Type: `application/json`

```json
{
  "name": "Fort Kochi",
  "description": "A historic coastal destination in Kerala",
  "category": "Historical",
  "city": "Kochi"
}
```

The create request uses a DTO rather than accepting the internal `Place` model directly. The server/repository assigns the new place's ID.

**Successful response:** `201 Created`

The response includes the created place. The `Location` header points to the endpoint for retrieving that place by ID.

### HTTP response codes

| Status code | Meaning |
|---|---|
| 200 OK | The request completed successfully. |
| 201 Created | The place was created successfully. |
| 204 No Content | The place was deleted successfully. |
| 400 Bad Request | The request failed validation. |
| 404 Not Found | The requested place does not exist. |

## Key Concepts Practised

- Object-oriented programming in C#.
- Interfaces, abstraction, and dependency inversion.
- Constructor injection and ASP.NET Core dependency injection.
- Separation of concerns using controller, service, and repository layers.
- REST API routing, model binding, and HTTP status codes.
- DTOs and Data Annotations validation.

## Roadmap

Planned improvements:

- [ ] Add update functionality with PUT and explore partial updates with PATCH.
- [ ] Introduce asynchronous programming with `async` / `await`.
- [ ] Add unit tests using xUnit and Moq.
- [ ] Replace in-memory storage with a relational database using Entity Framework Core.
- [ ] Add structured logging and centralized exception handling.
- [ ] Add authentication and authorization.
- [ ] Containerize the application with Docker and introduce CI/CD.
- [ ] Explore deployment to AWS.

## Project Status

**In development.**

WanderWise is an ongoing portfolio project. Features and documentation will evolve as the API grows.

> **Current limitation:** The repository uses in-memory storage. Place data is not persisted when the application stops or restarts.
