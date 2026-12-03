# Task Management API

A task management REST API built with ASP.NET Core on .NET 10, Entity Framework Core, PostgreSQL, and OpenAPI.

## Features

- Create, retrieve, update, and delete tasks.
- Partial task updates using `PATCH`.
- PostgreSQL persistence through Entity Framework Core and Npgsql.
- OpenAPI documentation and Swagger UI for API testing.

## API Endpoints

The controller is exposed under the `/MyTask` route.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/MyTask` | Retrieve all tasks |
| `GET` | `/MyTask/{id}` | Retrieve a task by ID |
| `POST` | `/MyTask` | Create a task |
| `PATCH` | `/MyTask/{id}` | Partially update a task |
| `DELETE` | `/MyTask/{id}` | Delete a task by ID |

Supported task statuses:

- `Pending`
- `In Progress`
- `Completed`

Supported priorities:

- `Low`
- `Medium`
- `High`

## Requirements

- .NET 10 SDK
- PostgreSQL
- Visual Studio 2026 or another compatible .NET development environment

## Database Configuration

Configure the `TaskManagementDb` connection string in `appsettings.json` or, preferably, in user secrets or environment-specific configuration:

Do not commit real database passwords or other secrets to source control.

## Running the Application

From the `TaskManagementApp` directory, restore dependencies and run the application: dotnet restore dotnet run

When running in the Development environment, Swagger UI is available at: /swagger

The OpenAPI document is available at: /openapi/v1.json


## Project Technologies

- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- PostgreSQL
- Npgsql
- OpenAPI
- Swagger UI