# WanderWise

A travel discovery application built with **C#, ASP.NET Core Web API and .NET**. WanderWise is a learning and portfolio project focused on building RESTful APIs, applying clean architecture principles, and exploring modern backend development practices.

## Project Overview

WanderWise aims to help users discover and explore interesting places to visit.

The project is being developed incrementally, starting with a backend API for managing travel destinations.

## Current Features

- Retrieve all places.
- Retrieve a place by its ID.
- Create a new place.
- Delete an existing place.
- Input validation using Data Annotations.
- Dependency Injection for service and repository layers.
- Separation of concerns using interfaces and implementations.
- Appropriate HTTP status codes and RESTful API responses.

## Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API
- **API Documentation:** Swagger / OpenAPI
- **Architecture:** Controller-Service-Repository pattern
- **Dependency Management:** Built-in ASP.NET Core Dependency Injection
- **Data Storage:** In-memory repository

## Architecture

The application follows a layered architecture to promote maintainability, testability and loose coupling.

```text
             HTTP Requests
                   |
                   v
          +------------------+
          | PlacesController |
          +------------------+
                   |
                   v
          +------------------+
          |  IPlaceService   |
          +------------------+
                   |
                   v
          +------------------+
          |  PlacesService   |
          +------------------+
                   |
                   v
          +------------------+
          | IPlaceRepository |
          +------------------+
                   |
                   v
          +------------------------+
          | InMemoryPlaceRepository|
          +------------------------+
                   |
                   v
             In-Memory Data
```

### Layer Responsibilities

**Controllers**
- Handle incoming HTTP requests.
- Delegate business operations to services.
- Return appropriate HTTP responses.

**Services**
- Handle business logic.
- Coordinate operations between controllers and repositories.
- Depend on repository interfaces rather than concrete implementations.

**Repositories**
- Handle data access operations.
- Currently use in-memory storage.
- Can be replaced with a database-backed implementation without requiring changes to the service layer.

**DTOs**
- Define the data accepted by API endpoints.
- Separate external API contracts from internal domain models.
- Apply request validation using Data Annotations.

**Interfaces**
- Define contracts for services and repositories.
- Support loose coupling and dependency inversion.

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

- .NET SDK compatible with the project's target framework.
- Visual Studio or Visual Studio Code.
- Git.

### Installation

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

5. Open the Swagger URL displayed in the application console to explore and test the API.

## API Endpoints

Base route: `/api/Places`

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Places` | Retrieve all places |
| GET | `/api/Places/{id}` | Retrieve a place by ID |
| POST | `/api/Places` | Create a new place |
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

Successful response: `201 Created`

The response includes the newly created place and its generated ID.

### HTTP Response Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | Resource successfully created |
| 204 No Content | Resource successfully deleted |
| 400 Bad Request | Request validation failed |
| 404 Not Found | Requested resource does not exist |

## Key Concepts Practised

- Object-Oriented Programming in C#.
- Interfaces and abstraction.
- Dependency Injection and constructor injection.
- SOLID principles, particularly Dependency Inversion.
- Repository and Service patterns.
- REST API design.
- DTOs and request validation.
- HTTP methods and status codes.
- ASP.NET Core routing and model binding.

## Roadmap

Planned improvements include:

- [ ] Implement PUT and PATCH endpoints.
- [ ] Introduce asynchronous programming with async/await.
- [ ] Add unit testing using xUnit and Moq.
- [ ] Integrate a relational database using Entity Framework Core.
- [ ] Implement structured logging and exception handling.
- [ ] Add authentication and authorization.
- [ ] Introduce Docker and CI/CD pipelines.
- [ ] Explore AWS deployment and cloud services.

## Project Status

**Currently in development.**

WanderWise is an ongoing project to strengthen backend engineering skills through practical implementation, testing and continuous improvement.

---

*Note: The current repository uses in-memory storage. Data is not persisted when the application stops.*
