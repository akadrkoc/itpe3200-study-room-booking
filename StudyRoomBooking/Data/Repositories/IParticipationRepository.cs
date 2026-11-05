using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

public interface IParticipationRepository
{
    // Gets all participants for a booking.
    Task<IEnumerable<Participation>?> GetByBookingAsync(int bookingId);

    // True if joined, false if not, null if the check failed.
    Task<bool?> IsParticipatingAsync(int bookingId, string userId);

    Task<bool> JoinAsync(int bookingId, string userId);
    Task<bool> LeaveAsync(int bookingId, string userId);
}