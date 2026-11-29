using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;
using Microsoft.AspNetCore.Identity;

namespace StudyRoomBooking.Data;

// Fills the database with example data on startup, but only if it is empty.
// The bookings are based on today's date, so there is always one session
// going on and some coming up.
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Rooms.AnyAsync())
        {
            return;
        }

        var rooms = new List<Room>
        {
            new Room { Name = "Room P35-101", Location = "Pilestredet 35", Capacity = 4 },
            new Room { Name = "Room P32-201", Location = "Pilestredet 32", Capacity = 12 },
            new Room { Name = "Room P52-301", Location = "Pilestredet 52", Capacity = 8 }
        };

        // Saved first, so the rooms get their ids before the bookings use them.
        db.Rooms.AddRange(rooms);
        await db.SaveChangesAsync();

        var now = DateTime.Now;
        var today = DateTime.Today;

        var bookings = new List<Booking>
        {
            // Going on right now, so one room always shows as busy.
            new Booking
            {
                RoomId = rooms[1].Id,
                Subject = "ITPE3200",
                Topic = "MVC and Entity Framework",
                StartTime = now.AddHours(-1),
                EndTime = now.AddHours(4),
                CreatedBy = "Student 1"
            },
            new Booking
            {
                RoomId = rooms[0].Id,
                Subject = "ITPE3200",
                Topic = "Group project work",
                StartTime = today.AddDays(1).AddHours(10),
                EndTime = today.AddDays(1).AddHours(12),
                CreatedBy = "Student 2"
            },
            new Booking
            {
                RoomId = rooms[2].Id,
                Subject = "DATA2410",
                Topic = "Exam preparation",
                StartTime = today.AddDays(2).AddHours(14),
                EndTime = today.AddDays(2).AddHours(16),
                CreatedBy = "Student 3"
            }
        };

        db.Bookings.AddRange(bookings);
        await db.SaveChangesAsync();
    }

    // The admin login is written in the README and the documentation,
    public const string AdminEmail = "admin@studyroom.no";
    public const string AdminPassword = "Admin123!";

    // Creates the Admin role and one admin user, if they do not exist yet.
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        if (!await roleManager.RoleExistsAsync(Roles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.Admin));
        }

        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = AdminEmail, Email = AdminEmail, EmailConfirmed = true };
            await userManager.CreateAsync(admin, AdminPassword);
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
        {
            await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}