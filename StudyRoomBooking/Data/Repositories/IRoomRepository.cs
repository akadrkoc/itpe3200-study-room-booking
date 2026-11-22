using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// Controllers depend on this interface, not on the database context.
// Methods return null or false on failure instead of throwing.
// Empty list means no results were found.
public interface IRoomRepository
{
    Task<IEnumerable<Room>?> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<bool?> ExistsAsync(int id);
    Task<bool> AddAsync(Room room);
    Task<bool> UpdateAsync(Room room);
    Task<bool> DeleteAsync(int id);

    // Null filters are ignored.
    // Start and end must be provided together.
    Task<IEnumerable<Room>?> SearchAsync(DateTime? start, DateTime? end, int? minCapacity, string? location);
}