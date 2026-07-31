# 🏋️ Gym Workout Tracker

<p align="center">
  Full-stack application for recording workouts and tracking fitness progress over time.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Angular-21-DD0031?logo=angular&logoColor=white" alt="Angular 21" />
  <img src="https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white" alt="PostgreSQL 17" />
  <img src="https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white" alt="Docker Compose" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="MIT License" />
</p>

---

## 📖 About

Gym Workout Tracker is a full-stack web application designed to help users consistently record their workouts and understand how their training habits change over time.

Instead of keeping scattered notes, users can store key workout details in one place, including exercise type, duration, calories burned, difficulty, fatigue, date, time and optional notes. Monthly progress tracking provides weekly statistics for any selected month, making it easier to compare activity levels, identify training patterns and maintain a more structured fitness routine.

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

Supported categories initially include:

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
```

Bash

```bash
cp .env.example .env
docker compose up -d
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

## 🗺️ Roadmap

- [x] Initialize repository
- [x] Create backend solution structure
- [x] Add Docker Compose and PostgreSQL
- [x] Complete Angular foundation
- [x] Implement authentication
- [x] Implement workout management
- [x] Implement monthly progress tracking
- [x] Add unit and integration tests
- [ ] Complete responsive UI
- [ ] Record application demo

---

## 📌 Status

The backend implementation is feature-complete and includes:

- JWT authentication and authorization
- Workout management
- Monthly progress tracking
- Unit and integration tests

The Angular frontend is currently under active development.

---

## 👤 Author

**Dmitar Štrbac**

Faculty of Technical Sciences, University of Novi Sad

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
