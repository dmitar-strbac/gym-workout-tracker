# 🏗️ Architecture

## Overview

Gym Workout Tracker follows a **layered modular monolith** architecture, providing a clear separation of responsibilities while keeping the application simple to develop, test and maintain.

The solution is organized into four backend projects, each with a single well-defined responsibility.

| Project                       | Responsibility                                                                 |
| ----------------------------- | ------------------------------------------------------------------------------ |
| **GymTracker.Api**            | HTTP endpoints, middleware, dependency injection and application configuration |
| **GymTracker.Application**    | Application use cases, DTOs, validation and business orchestration             |
| **GymTracker.Domain**         | Domain entities, enums and core business rules                                 |
| **GymTracker.Infrastructure** | Database access, authentication and external infrastructure concerns           |

---

## Dependency Direction

```text
Api
├── Application
└── Infrastructure
      ├── Application
      └── Domain

Application
└── Domain

Domain
└── No project dependencies
```

The dependency direction ensures that the business logic remains independent of frameworks, databases and delivery mechanisms.

---

## Frontend

The frontend is implemented using **Angular** and organized by feature modules to keep related components, services and models together.

---

## Database

The application uses **PostgreSQL** as its relational database, with data access implemented through **Entity Framework Core**.

---

## Authentication

Authentication is based on **ASP.NET Core Identity** with **JWT** access tokens for securing API endpoints and isolating user-specific data.

---

## Architectural Decision

A modular monolith was chosen because the application represents a single business domain and does not require the operational complexity of microservices.

This approach provides:

- simple deployment;
- straightforward testing and debugging;
- clear separation of responsibilities;
- maintainable and scalable codebase;
- flexibility for future growth.
