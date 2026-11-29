# StudyRoom

StudyRoom is a booking system for university study rooms, made for the ITPE3200 Web Applications course at OsloMet.

The project contains **two sub-applications** with the same features but different architectures:

| | Sub-application 1 | Sub-application 2 |
|---|---|---|
| Architecture | ASP.NET Core MVC | ASP.NET Core Web API + React SPA |
| UI | Razor Views + Bootstrap 5 | React + React Bootstrap (Vite) |
| Login | Cookie (ASP.NET Core Identity) | JWT token (ASP.NET Core Identity) |
| Data to the UI | ViewModels | DTOs (JSON) |

Both use the same models, repositories, business rules (`BookingService`) and SQLite database.

## Features

- **Rooms:** browse, search by name/location and minimum capacity, see if a room is free right now.
- **Bookings:** create, edit and cancel your own bookings. Overlapping bookings and bookings in the past are rejected. Search by course code and date range.
- **Participation:** join or leave other students' study sessions. A session cannot have more participants than the room's capacity.
- **Messages:** write messages on a booking. Only the author can edit or delete a message.
- **Accounts:** register, log in and log out. Email addresses of other users are only shown to logged-in users.

## Team

| Name | GitHub |
|---|---|
| Abdulkadir Koc | [@akadrkoc](https://github.com/akadrkoc) |
| Elias Kolsvik Eide | [@EliasEidee](https://github.com/EliasEidee) |
| Jonas Haugedal | [@johau26](https://github.com/johau26) |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 22 or newer (includes npm). Only needed for sub-application 2.

No database server is needed. SQLite creates the database file automatically.

## How to run

```bash
git clone https://github.com/akadrkoc/itpe3200-study-room-booking.git
cd itpe3200-study-room-booking
```

Always start the apps **from their own project folder**, as shown below. The database path is relative to that folder.

### Sub-application 1: MVC

```bash
cd StudyRoomBooking
dotnet run
```

Open the address shown in the terminal, normally **http://localhost:5168**.

### Sub-application 2: API + React SPA

The API and the SPA must run **at the same time, in two terminals**.

**Terminal 1: the API**

```bash
cd StudyRoomBooking.Api
dotnet run
```

The API runs on **http://localhost:5179**. Keep this terminal open.

**Terminal 2: the SPA**

```bash
cd StudyRoomBooking.Spa
npm install
npm run dev
```

Open **http://localhost:5173**.

> If port 5173 is busy, Vite picks another port and shows it in the terminal. The API accepts any port on localhost, so the SPA still works.

No extra configuration is needed. The JWT signing key is included in `StudyRoomBooking.Api/appsettings.json` so the API runs on any machine (see the documentation, Section 6).

## Login

You can register a new account on the **Register** page in either app.

<!--
A pre-made admin account is created on startup. Only admins can create, edit and delete rooms.

| Role | Email | Password |
|---|---|---|
| Admin | admin@studyroom.no | Admin123! |
-->

Both apps use the same database, so an account made in one app also works in the other.

## Database

The SQLite database (`StudyRoomBooking/studyroom.db`) is created automatically the first time either app starts. On startup the app:

- applies all migrations
- adds example rooms
- adds example bookings based on today's date, so there is always one session going on and a few coming up

### Reset the database

1. Stop all running apps.
2. Delete `StudyRoomBooking/studyroom.db` (and `studyroom.db-shm` / `studyroom.db-wal` if they exist).
3. Start an app again. A new database with example data is created.

## Tests

The backend unit tests (xUnit + NSubstitute) test the booking rules in `BookingService`:

```bash
dotnet test StudyRoomBooking.Tests
```

## Project structure

```
itpe3200-study-room-booking/
├── StudyRoomBooking/            Sub-app 1 (MVC). Also holds the shared models, data layer and services
│   ├── Controllers/             Rooms, Bookings, Messages, Account, Home
│   ├── Data/
│   │   ├── Repositories/        Room, Booking, Message and Participation repositories (+ interfaces)
│   │   ├── ApplicationDbContext.cs
│   │   └── DbSeeder.cs          Example data on startup
│   ├── Migrations/              EF Core migrations
│   ├── Models/                  Room, Booking, Message, Participation
│   ├── Services/                BookingService: overlap, capacity and join/leave rules
│   ├── ViewModels/              Data shaped for each page
│   ├── Views/                   Razor pages
│   └── wwwroot/                 CSS, JavaScript and libraries
│
├── StudyRoomBooking.Api/        Sub-app 2 backend (Web API)
│   ├── Controllers/             Rooms, Bookings, Messages, Auth (JWT)
│   └── DTOs/                    Data sent to and from the SPA
│
├── StudyRoomBooking.Spa/        Sub-app 2 frontend (React + Vite)
│   └── src/
│       ├── services/            apiClient.js and one service per entity: all HTTP calls
│       ├── auth/                Login state, login/register pages, protected routes
│       ├── rooms/ bookings/ messages/   Pages and components per feature
│       └── shared/              Layout, formatting, error messages
│
└── StudyRoomBooking.Tests/      Unit tests for BookingService
```

### Main design choices

- **Repository pattern:** controllers never use the database directly. They go through repository interfaces, which makes the code testable and keeps database errors in one place. A repository logs the error and returns `null` or `false`, so the app shows a message instead of crashing.
- **Shared data layer:** the API references the MVC project, so both apps use the same models, repositories and `BookingService`. A business rule only has to be written once.
- **Rules are checked on the server:** the UI hides buttons the user may not use, but the server always checks again (for example, only the owner can edit a booking or message).

## Sources

We followed the error handling and logging approach taught in the ITPE3200 course. AI usage is described in the project documentation, Section 7.