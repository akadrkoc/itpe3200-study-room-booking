using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// Controllers depend on this interface, not on the database context.
public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<IEnumerable<Booking>> GetByRoomAsync(int roomId);

    // True if the room is already booked in the given time span.
    // excludeBookingId is used when editing, so a booking is not
    // compared against itself.
    Task<bool> HasOverlapAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null);

    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(int id);
}