# StudyRoom

StudyRoom is a simple booking system for university study rooms.  
It was made for the ITPE3200 course at OsloMet.

Users can:

- **See the study rooms** – View a list of all rooms you can book.
- **Check when a room is free** – See which times are already taken and which are open.
- **Book a room** – Reserve a room for a specific time.
- **Change a booking** – Edit the time or details of a booking you made.
- **Cancel a booking** – Remove a booking you no longer need.
The system makes sure that two people cannot book the same room at the same time. If a time is already taken, you will get a message and the booking will not be saved.

## Team

| Name | GitHub |
|---|---|
| Abdulkadir Koc | [@akadrkoc](https://github.com/akadrkoc) |
| Elias Kolsvik Eide | [@EliasEidee](https://github.com/EliasEidee) |
| Jonas Haugedal | [@johau26](https://github.com/johau26) |

## Built With

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- SQLite
- Bootstrap 5

## How to Run

You need the **.NET 10 SDK**.

You do not need a database server or Node.js.

```bash
git clone https://github.com/akadrkoc/itpe3200-study-room-booking.git
cd itpe3200-study-room-booking/StudyRoomBooking
dotnet run
```

Open the address shown in the terminal.  
It usually looks like:

```
https://localhost:5xxx
```

## Database

The database is created automatically when the application starts.

The application also:

- Applies the migrations
- Adds example rooms
- Adds example bookings

The example bookings use the current date. This means there is always one current booking and a few upcoming bookings.

### Reset the Database

To start with a fresh database:

1. Stop the application.
2. Delete the following file:

   ```
   StudyRoomBooking/studyroom.db
   ```

3. Start the application again:

   ```bash
   dotnet run
   ```

A new database with example data will be created.

## Project Structure

```
itpe3200-study-room-booking/
├── StudyRoomBooking/
│   ├── Controllers/
│   │   ├── BookingsController.cs
│   │   ├── HomeController.cs
│   │   └── RoomsController.cs
│   │
│   ├── Data/
│   │   ├── Repositories/
│   │   │   ├── BookingRepository.cs
│   │   │   ├── IBookingRepository.cs
│   │   │   ├── IRoomRepository.cs
│   │   │   └── RoomRepository.cs
│   │   ├── ApplicationDbContext.cs
│   │   └── DbSeeder.cs
│   │
│   ├── Migrations/
│   │
│   ├── Models/
│   │   ├── Booking.cs
│   │   ├── ErrorViewModel.cs
│   │   └── Room.cs
│   │
│   ├── Properties/
│   │
│   ├── Services/
│   │
│   ├── ViewModels/
│   │   ├── BookingDetailsViewModel.cs
│   │   ├── BookingFormViewModel.cs
│   │   ├── BookingListItemViewModel.cs
│   │   ├── RoomDetailsViewModel.cs
│   │   ├── RoomListItemViewModel.cs
│   │   └── SessionListItemViewModel.cs
│   │
│   ├── Views/
│   │   ├── Bookings/
│   │   │   ├── _BookingForm.cshtml
│   │   │   ├── Create.cshtml
│   │   │   ├── Delete.cshtml
│   │   │   ├── Details.cshtml
│   │   │   ├── Edit.cshtml
│   │   │   └── Index.cshtml
│   │   ├── Home/
│   │   │   ├── Index.cshtml
│   │   │   └── Privacy.cshtml
│   │   ├── Rooms/
│   │   │   ├── Details.cshtml
│   │   │   └── Index.cshtml
│   │   ├── Shared/
│   │   │   ├── _Layout.cshtml
│   │   │   ├── _Layout.cshtml.css
│   │   │   ├── _ValidationScriptsPartial.cshtml
│   │   │   └── Error.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   │
│   ├── wwwroot/
│   │
│   ├── appsettings.Development.json
│   ├── appsettings.json
│   ├── Program.cs
│   └── StudyRoomBooking.csproj
│
├── .gitignore
└── README.md
```

| Folder | What it does |
|---|---|
| **Controllers** | Receive what the user does (for example, clicking "Book") and decide what should happen next. |
| **Data** | Everything related to the database, including the code that adds the example data (`DbSeeder.cs`). |
| **Data/Repositories** | The only place that reads from and writes to the database. |
| **Migrations** | Instructions for building and updating the database tables. These are created automatically. |
| **Models** | Describe the main things in the system: a **Room** and a **Booking**. |
| **Services** | Contain the booking rules, such as "a room cannot be booked twice at the same time". |
| **ViewModels** | Package the data in the exact shape a page needs. |
| **Views** | The pages the user sees in the browser. |
| **wwwroot** | Static files such as styles (CSS), scripts (JavaScript), libraries and the site icon. |
| **Program.cs** | The starting point of the application. This is the first code that runs. |
 
### Why Use Repositories?
 
The Controllers never talk to the database directly. Instead, they go through two "helpers":
 
- `IRoomRepository` – for everything about rooms
- `IBookingRepository` – for everything about bookings
Think of a repository like a librarian. You do not go into the storage room yourself. You ask the librarian, and they get the book for you.
 
This has two benefits:
 
1. **It is easier to test.** The code can be tested without a real database by replacing the repository with a fake one.
2. **It is safer.** If something goes wrong with the database, the repository writes the error to the log and returns `null` or `false`. This way, the website keeps running instead of crashing.

## Sources

We followed the error handling and logging approach taught in the ITPE3200 course. The program logs errors and returns null or false instead of throwing exceptions. We understood the method and wrote the code ourselves. No code was copied.