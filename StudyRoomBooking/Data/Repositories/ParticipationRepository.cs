using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

public class ParticipationRepository : IParticipationRepository
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<ParticipationRepository> _logger;

    public ParticipationRepository(
        ApplicationDbContext db,
        ILogger<ParticipationRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    // READ: Get participants for a specific booking
    public async Task<IEnumerable<Participation>?> GetByBookingAsync(int bookingId)
    {
        try
        {
            return await _db.Participations
                .Include(p => p.User)
                .Where(p => p.BookingId == bookingId)
                .OrderBy(p => p.JoinedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to load participants for booking {BookingId}",
                bookingId);

            return null;
        }
    }

    // READ: Check if a user has joined a booking
    public async Task<bool?> IsParticipatingAsync(int bookingId, string userId)
    {
        try
        {
            return await _db.Participations
                .AnyAsync(p => p.BookingId == bookingId && p.UserId == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to check participation for booking {BookingId}",
                bookingId);

            return null;
        }
    }

    // CREATE: Join a booking
    public async Task<bool> JoinAsync(int bookingId, string userId)
    {
        try
        {
            var alreadyJoined = await _db.Participations
                .AnyAsync(p => p.BookingId == bookingId && p.UserId == userId);

            if (alreadyJoined)
                return false;

            var participation = new Participation
            {
                BookingId = bookingId,
                UserId = userId,
                JoinedAt = DateTime.Now
            };

            _db.Participations.Add(participation);
            await _db.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to join booking {BookingId}",
                bookingId);

            return false;
        }
    }

    // DELETE: Leave a booking
    public async Task<bool> LeaveAsync(int bookingId, string userId)
    {
        try
        {
            var participation = await _db.Participations
                .FirstOrDefaultAsync(p =>
                    p.BookingId == bookingId && p.UserId == userId);

            if (participation == null)
                return false;

            _db.Participations.Remove(participation);
            await _db.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to leave booking {BookingId}",
                bookingId);

            return false;
        }
    }
}
