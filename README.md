# Mini Ticketing System for Support Requests

A full-stack web application for creating, tracking, and managing support tickets. Built using ASP.NET Core Web API and Angular, following Clean Architecture principles.

## Overview

The Mini Ticketing System provides a centralized platform for managing support requests. Users can create tickets, track their status, add comments, upload attachments, and manage ticket information through a responsive web interface.

The project demonstrates practical implementation of RESTful APIs, Clean Architecture, Entity Framework Core, authentication, authorization, and modern frontend development.

## Features

### Ticket Management
- Create, view, update, and delete support tickets.
- Manage ticket priorities (Low, Medium, High).
- Manage ticket statuses (Open, In Progress, Closed).
- View detailed ticket information.
- Add comments to tickets.
- Upload and manage ticket attachments.

### Search and Organization
- Search tickets by title.
- Filter tickets by status and priority.
- Sort ticket lists.
- Paginate ticket results.

### Dashboard
- Display the total number of Open tickets.
- Display the total number of In Progress tickets.
- Display the total number of Closed tickets.

### Authentication and Authorization
- User registration and login.
- JWT-based authentication.
- ASP.NET Core Identity for user management.
- Role-based authorization.
- Dynamic role creation and assignment.

### User Interface
- Responsive design using Bootstrap 5.
- Navigation bar for application navigation.
- Toast notifications for CRUD operations.
- Ticket creation, editing, deletion, and details views.

## Technologies Used

### Backend
- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- AutoMapper
- ASP.NET Core Identity
- JWT Authentication
- Swagger / OpenAPI

### Frontend
- Angular 17
- TypeScript
- Bootstrap 5
- RxJS
- Angular Router
- JWT Decode

### Architecture and Tools
- Clean Architecture
- Repository Pattern
- Visual Studio
- Visual Studio Code

## Project Architecture

The backend follows Clean Architecture, separating responsibilities into four main layers:

| Layer | Responsibility |
|---|---|
| TicketingSystem.API | API endpoints, controllers, and application entry point. |
| TicketingSystem.Application | Business services, DTOs, interfaces, helpers, and mapping. |
| TicketingSystem.Domain | Core entities and enumerations. |
| TicketingSystem.Infrastructure | Database access, repositories, Identity, configurations, and migrations. |

### Backend Structure

```text
TicketingSystem/
├── TicketingSystem.API/
│   ├── Controllers/
│   │   ├── AccountController.cs
│   │   └── TicketsController.cs
│   ├── wwwroot/
│   ├── appsettings.json
│   └── Program.cs
│
├── TicketingSystem.Application/
│   ├── Common/
│   ├── DTO/
│   ├── Helper/
│   ├── Interfaces/
│   ├── Mapping/
│   └── Service/
│
├── TicketingSystem.Domain/
│   ├── Entity/
│   └── Enum/
│
└── TicketingSystem.Infrastructure/
    ├── Common/
    ├── Configuration/
    ├── Database/
    ├── Identity/
    ├── Migrations/
    └── Repository/
```

### Frontend Structure

```text
TicketingSystem-UI/
└── src/
    ├── app/
    ├── assets/
    ├── components/
    │   ├── dashboard/
    │   ├── login/
    │   ├── navbar/
    │   ├── ticket-create/
    │   ├── ticket-delete/
    │   ├── ticket-details/
    │   ├── ticket-edit/
    │   ├── ticket-list/
    │   └── toast/
    ├── environments/
    ├── guards/
    ├── models/
    ├── services/
    ├── main.ts
    └── styles.css
```

## Database

The application uses Microsoft SQL Server with Entity Framework Core.

Database management is handled through EF Core Code-First Migrations.

The main ticket entity includes:

| Property | Description |
|---|---|
| TicketId | Unique ticket identifier. |
| Title | Ticket title. |
| Description | Ticket description. |
| Priority | Low, Medium, or High. |
| Status | Open, In Progress, or Closed. |
| CreatedDate | Ticket creation date. |
| CreatedBy | User who created the ticket. |

## Getting Started

### Prerequisites

Make sure you have the following installed:

- .NET 10 SDK
- Node.js and npm
- Angular CLI 17
- Microsoft SQL Server
- Visual Studio
- Visual Studio Code

### 1. Clone the Repository

```bash
git clone <repository-url>
cd <repository-folder>
```

### 2. Backend Setup

Navigate to the API project directory:

```bash
cd TicketingSystem.API
```

Restore dependencies:

```bash
dotnet restore
```

### 3. Configure Application Settings

Before running the backend, configure the following settings in `appsettings.json` or through secure configuration providers:

- SQL Server Connection String.
- JWT Secret Key.
- JWT Valid Issuer.
- JWT Valid Audience.

**Important:** Never commit actual database credentials, passwords, or JWT secret keys to source control.

### 4. Apply Database Migrations

Make sure your SQL Server instance is running and the connection string is configured.

Apply the existing Entity Framework Core migrations:

```bash
dotnet ef database update \
  --project <Infrastructure-project-path> \
  --startup-project <API-project-path> \
  --context TicketingSystemDbContext
```

Replace the project paths with the actual paths in your repository.

### 5. Run the Backend

From the API project directory:

```bash
dotnet run
```

The API will start using the configured application URLs.

Swagger documentation is available through the Swagger UI when enabled.

### 6. Frontend Setup

Open a separate terminal and navigate to the Angular project:

```bash
cd TicketingSystem-UI
```

Install dependencies:

```bash
npm install
```

Start the Angular development server:

```bash
ng serve
```

Open your browser at:

```text
http://localhost:4200
```

Make sure the frontend API configuration points to the running backend URL.

## Authentication Flow

The application uses ASP.NET Core Identity for user management and JWT for authentication.

1. Users register through the registration endpoint.
2. User accounts are managed using ASP.NET Core Identity.
3. Roles are created dynamically when needed.
4. Users are assigned roles during registration.
5. During login, the application validates user credentials.
6. A JWT containing user claims and role information is generated.
7. The token is used to authenticate subsequent API requests.

## API Documentation

Swagger / OpenAPI is integrated into the backend to provide interactive API documentation and endpoint testing.

## Purpose

This project was developed for practical training and to strengthen understanding of:

- Clean Architecture principles.
- ASP.NET Core Web API development.
- Angular application development.
- Entity Framework Core and database management.
- RESTful API design and CRUD operations.
- Authentication and role-based authorization.
- Full-stack application integration.

---

**Mini Ticketing System – Support Requests Management**