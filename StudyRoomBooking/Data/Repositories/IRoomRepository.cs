using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// Controllers depend on this interface, not on the database context.
// Methods return null or false on failure instead of throwing.
public interface IRoomRepository
{
    Task<IEnumerable<Room>?> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<bool> AddAsync(Room room);
    Task<bool> UpdateAsync(Room room);
    Task<bool> DeleteAsync(int id);
}