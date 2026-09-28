using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// All database access for bookings.
public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(ApplicationDbContext db, ILogger<BookingRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<Booking>?> GetAllAsync()
    {
        try
        {
            return await _db.Bookings
                .Include(b => b.Room)
                .OrderBy(b => b.StartTime)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ToListAsync() failed in GetAllAsync(), error message: {e}", e.Message);
            return null;
        }
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        try
        {
            return await _db.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] FirstOrDefaultAsync() failed in GetByIdAsync() for BookingId {BookingId}, error message: {e}", id, e.Message);
            return null;
        }
    }

    public async Task<IEnumerable<Booking>?> GetByRoomAsync(int roomId)
    {
        try
        {
            return await _db.Bookings
                .Where(b => b.RoomId == roomId)
                .OrderBy(b => b.StartTime)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ToListAsync() failed in GetByRoomAsync() for RoomId {RoomId}, error message: {e}", roomId, e.Message);
            return null;
        }
    }

    // Two bookings overlap when one starts before the other ends and ends
    // after the other starts. Bookings that only touch are allowed.
    public async Task<bool?> HasOverlapAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)
    {
        try
        {
            return await _db.Bookings
                .Where(b => b.RoomId == roomId)
                .Where(b => excludeBookingId == null || b.Id != excludeBookingId)
                .AnyAsync(b => b.StartTime < end && b.EndTime > start);
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] AnyAsync() failed in HasOverlapAsync() for RoomId {RoomId}, error message: {e}", roomId, e.Message);
            return null;
        }
    }

    public async Task<bool> AddAsync(Booking booking)
    {
        try
        {
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] failed to add booking {@booking}, error message: {e}", booking, e.Message);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Booking booking)
    {
        try
        {
            // Missing booking is not an error, so it is not logged.
            if (!await _db.Bookings.AnyAsync(b => b.Id == booking.Id))
            {
                return false;
            }

            _db.Bookings.Update(booking);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] failed to update BookingId {BookingId}, error message: {e}", booking.Id, e.Message);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var booking = await _db.Bookings.FindAsync(id);
            if (booking is null)
            {
                return false;
            }

            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] failed to delete BookingId {BookingId}, error message: {e}", id, e.Message);
            return false;
        }
    }
}