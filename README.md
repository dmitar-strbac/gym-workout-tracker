# 🏋️ Gym Workout Tracker

<p align="center">
  A modern full-stack fitness tracking application built with ASP.NET Core, Angular and PostgreSQL for recording workouts, tracking monthly progress and visualizing training consistency.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Angular-21-DD0031?logo=angular&logoColor=white" alt="Angular 21" />
  <img src="https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white" alt="PostgreSQL 17" />
  <img src="https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white" alt="Docker Compose" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="MIT License" />
</p>

<p align="center">
  <img src="docs/images/demo.gif" width="900" alt="Application Demo" />
</p>

---

## 📖 About

Gym Workout Tracker is a full-stack web application designed to help users consistently record their workouts and understand how their training habits change over time.

Users can record workouts including exercise type, duration, calories burned, difficulty, fatigue, date, time and optional notes. Monthly progress tracking provides weekly statistics for any selected month, helping users analyze training consistency over time.

---

## 📸 Screenshots

<p align="center">
  <img src="docs/images/login.png" width="48%" alt="Login" />
  <img src="docs/images/dashboard.png" width="48%" alt="Dashboard" />
</p>

<p align="center">
  <img src="docs/images/workouts.png" width="48%" alt="Workouts" />
  <img src="docs/images/progress.png" width="48%" alt="Progress" />
</p>

---

## ✨ Features

### Authentication

- User registration and login
- JWT-based authentication
- Secure password storage
- User-specific workout data

### Workout Management

Users can create, view, update and delete workouts containing:

- exercise type;
- duration;
- calories burned;
- difficulty from 1 to 10;
- fatigue from 1 to 10;
- date and time;
- optional notes.

Supported workout categories include:

- Cardio
- Strength Training
- Flexibility

### Progress Tracking

Users can select a month and review weekly statistics:

- total workout duration;
- number of workouts;
- average difficulty;
- average fatigue.

---

## 🏗️ Architecture

The backend follows a layered **modular monolith** architecture.

```text
               GymTracker.Api
              /             \
             ▼               ▼
GymTracker.Application   GymTracker.Infrastructure
             │               │
             └───────┬───────┘
                     ▼
             GymTracker.Domain
```

| Project                     | Responsibility                            |
| --------------------------- | ----------------------------------------- |
| `GymTracker.Domain`         | Domain entities and business rules        |
| `GymTracker.Application`    | Use cases, contracts, DTOs and validation |
| `GymTracker.Infrastructure` | Database access and authentication        |
| `GymTracker.Api`            | HTTP API, middleware and configuration    |

The application follows a layered architecture where business logic remains independent of infrastructure concerns.

Each layer has a single responsibility and communicates only with adjacent layers, promoting clear separation of concerns, maintainability and testability.

---

## 🧱 Project Structure

```text
gym-workout-tracker/
├── backend/
│   ├── src/
│   │   ├── GymTracker.Api/
│   │   ├── GymTracker.Application/
│   │   ├── GymTracker.Domain/
│   │   └── GymTracker.Infrastructure/
│   ├── tests/
│   │   ├── GymTracker.UnitTests/
│   │   └── GymTracker.IntegrationTests/
│   ├── Directory.Build.props
│   └── GymTracker.slnx
├── frontend/
│   └── gym-tracker-web/
├── docs/
│   └── architecture.md
├── docker-compose.yml
├── global.json
└── README.md
```

---

## 🛠️ Technology Stack

### Backend

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity
- PostgreSQL
- xUnit

### Frontend

- Angular 21
- TypeScript
- SCSS
- Reactive Forms
- RxJS

### Tooling

- Docker Compose
- Git and GitHub
- EditorConfig
- OpenAPI

---

## 🌐 API Overview

The backend exposes a RESTful API for authentication, workout management and monthly progress tracking.

Endpoints marked as protected require a valid JWT access token.

### Authentication

| Method | Endpoint             | Description                           | Authorization |
| ------ | -------------------- | ------------------------------------- | ------------- |
| `POST` | `/api/auth/register` | Register a new user                   | Public        |
| `POST` | `/api/auth/login`    | Authenticate a user and receive JWT   | Public        |
| `GET`  | `/api/auth/me`       | Retrieve the currently signed-in user | Required      |

### Workouts

| Method   | Endpoint                    | Description                                        | Authorization |
| -------- | --------------------------- | -------------------------------------------------- | ------------- |
| `POST`   | `/api/workouts`             | Create a new workout                               | Required      |
| `GET`    | `/api/workouts`             | Retrieve the user's workouts with optional filters | Required      |
| `GET`    | `/api/workouts/{workoutId}` | Retrieve a specific workout                        | Required      |
| `PUT`    | `/api/workouts/{workoutId}` | Update an existing workout                         | Required      |
| `DELETE` | `/api/workouts/{workoutId}` | Delete an existing workout                         | Required      |

### Progress

| Method | Endpoint                | Description                                             | Authorization |
| ------ | ----------------------- | ------------------------------------------------------- | ------------- |
| `GET`  | `/api/progress/monthly` | Retrieve weekly workout statistics for a selected month | Required      |

---

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- Docker Desktop
- Git

### Clone the Repository

```powershell
git clone https://github.com/dmitar-strbac/gym-workout-tracker.git
cd gym-workout-tracker
```

### Start PostgreSQL

PowerShell

```powershell
Copy-Item .env.example .env
docker compose up -d
dotnet ef database update
```

Bash

```bash
cp .env.example .env
docker compose up -d
dotnet ef database update
```

### Run the Backend

```powershell
dotnet restore backend/GymTracker.slnx
dotnet run --project backend/src/GymTracker.Api
```

### Run the Frontend

```powershell
cd frontend/gym-tracker-web
npm install
npm start
```

The frontend is typically available at:

```text
http://localhost:4200
```

The backend API is typically available at:

```text
http://localhost:5101
```

Interactive API documentation is available at:

```text
http://localhost:5101/swagger
```

---

## ⚙️ Environment Variables

The application uses the following environment variables for local development.

| Variable          | Description              |
| ----------------- | ------------------------ |
| POSTGRES_DB       | PostgreSQL database name |
| POSTGRES_USER     | PostgreSQL username      |
| POSTGRES_PASSWORD | PostgreSQL password      |
| POSTGRES_HOST     | PostgreSQL host          |
| POSTGRES_PORT     | PostgreSQL port          |

---

## 🧪 Quality Checks

The backend test suite includes both unit and integration tests.

Run backend checks:

```powershell
dotnet build backend/GymTracker.slnx
dotnet test backend/GymTracker.slnx
```

Run frontend checks:

```powershell
cd frontend/gym-tracker-web
npm run build
npm test
```

Validate Docker configuration:

```powershell
docker compose config
```

---

## 💡 Design Decisions

The project intentionally avoids a generic repository pattern.

Each aggregate exposes only the operations it actually requires, keeping the persistence layer focused on business use cases rather than generic CRUD abstractions.

Authentication is implemented using ASP.NET Core Identity, while business entities remain independent from Identity-specific concerns.

---

## ⭐ Project Highlights

- Clean Architecture
- Modular Monolith
- Feature-based Angular architecture
- Standalone Components
- RESTful API
- ASP.NET Core Identity
- Angular Signals
- JWT Authentication
- Responsive UI
- Dockerized PostgreSQL
- Unit & Integration Testing

---

## 👤 Author

**[Dmitar Štrbac](https://github.com/dmitar-strbac)**

Faculty of Technical Sciences, University of Novi Sad

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
