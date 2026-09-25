using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// All database access for bookings.
public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _db;

    public BookingRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _db.Bookings
            .Include(b => b.Room)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _db.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Booking>> GetByRoomAsync(int roomId)
    {
        return await _db.Bookings
            .Where(b => b.RoomId == roomId)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    // Two bookings overlap when one starts before the other ends and ends
    // after the other starts. Bookings that only touch are allowed, so one
    // group can leave as the next arrives.
    public async Task<bool> HasOverlapAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)
    {
        return await _db.Bookings
            .Where(b => b.RoomId == roomId)
            .Where(b => excludeBookingId == null || b.Id != excludeBookingId)
            .AnyAsync(b => b.StartTime < end && b.EndTime > start);
    }

    public async Task AddAsync(Booking booking)
    {
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        _db.Bookings.Update(booking);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking is not null)
        {
            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();
        }
    }
}