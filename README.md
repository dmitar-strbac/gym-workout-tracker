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

Instead of keeping scattered notes, users can store key workout details in one place, including exercise type, duration, calories burned, difficulty, fatigue, date, time and optional notes. Monthly progress tracking makes it easier to compare weekly activity, identify patterns and maintain a more structured training routine.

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
- Other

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
    ↓
GymTracker.Application
    ↓
GymTracker.Domain

GymTracker.Api
    ↓
GymTracker.Infrastructure
    ↓
GymTracker.Application
    ↓
GymTracker.Domain
```

| Project                     | Responsibility                            |
| --------------------------- | ----------------------------------------- |
| `GymTracker.Domain`         | Domain entities and business rules        |
| `GymTracker.Application`    | Use cases, contracts, DTOs and validation |
| `GymTracker.Infrastructure` | Database access and authentication        |
| `GymTracker.Api`            | HTTP API, middleware and configuration    |

The project aims to follow SOLID principles, separation of concerns, clean code and dependency inversion.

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

- Angular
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
git clone https://github.com/YOUR_USERNAME/gym-workout-tracker.git
cd gym-workout-tracker
```

### Start PostgreSQL

```powershell
Copy-Item .env.example .env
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

---

## 🧪 Quality Checks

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

## 🌿 Git Workflow

```text
main
└── develop
    ├── feat/project-foundation
    ├── feat/authentication
    ├── feat/workout-management
    └── feat/progress-tracking
```

Example commit messages:

```text
chore: establish project foundation
feat: implement user authentication
feat: add workout management
feat: implement monthly progress tracking
test: add workout service tests
docs: update project documentation
```

---

## 🗺️ Roadmap

- [x] Initialize repository
- [x] Create backend solution structure
- [x] Add Docker Compose and PostgreSQL
- [ ] Complete Angular foundation
- [ ] Implement authentication
- [ ] Implement workout management
- [ ] Implement monthly progress tracking
- [ ] Add unit and integration tests
- [ ] Complete responsive UI
- [ ] Record application demo

---

## 📌 Status

The project is currently in the **foundation phase**.

Core application features are still under development.

---

## 👤 Author

**Dmitar Štrbac**

Faculty of Technical Sciences, University of Novi Sad

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
