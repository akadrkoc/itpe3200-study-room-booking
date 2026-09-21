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
    }
}