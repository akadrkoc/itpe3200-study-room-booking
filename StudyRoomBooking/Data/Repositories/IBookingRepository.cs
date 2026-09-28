using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// Controllers depend on this interface, not on the database context.
public interface IBookingRepository
{
    Task<IEnumerable<Booking>?> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<IEnumerable<Booking>?> GetByRoomAsync(int roomId);

    // True if the room is taken, false if free, null if the check failed.
    Task<bool?> HasOverlapAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null);

    Task<bool> AddAsync(Booking booking);
    Task<bool> UpdateAsync(Booking booking);
    Task<bool> DeleteAsync(int id);
}