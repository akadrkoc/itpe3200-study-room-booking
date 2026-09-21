using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed data so the app has rooms to show from the start
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Room P35-101", Location = "Pilestredet 35", Capacity = 4 },
            new Room { Id = 2, Name = "Room P32-201", Location = "Pilestredet 32", Capacity = 12 },
            new Room { Id = 3, Name = "Room P52-301", Location = "Pilestredet 52", Capacity = 8 }
        );

        // Sample bookings for testing, so we don't have to be created by hand.
        // Dates are fixed on purpose: dynamic values like DateTime.Now would make
        // EF Core generate a new migration every time.
        modelBuilder.Entity<Booking>().HasData(
            new Booking
            {
                Id = 1,
                RoomId = 1,
                Subject = "ITPE3200",
                Topic = "MVC and Entity Framework",
                StartTime = new DateTime(2026, 10, 1, 10, 0, 0),
                EndTime = new DateTime(2026, 10, 1, 12, 0, 0),
                CreatedBy = "Student 1"
            },
            new Booking
            {
                Id = 2,
                RoomId = 2,
                Subject = "DATA2410",
                Topic = "Exam preparation",
                StartTime = new DateTime(2026, 10, 2, 14, 0, 0),
                EndTime = new DateTime(2026, 10, 2, 16, 0, 0),
                CreatedBy = "Student 2"
            },
            new Booking
            {
                Id = 3,
                RoomId = 1,
                Subject = "ITPE3200",
                Topic = "Group project work",
                StartTime = new DateTime(2026, 10, 3, 9, 0, 0),
                EndTime = new DateTime(2026, 10, 3, 11, 0, 0),
                CreatedBy = "Student 3"
            }
        );
    }
}