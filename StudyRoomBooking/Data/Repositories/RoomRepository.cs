using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// All database access for rooms. Async so the server can handle other
// requests while waiting for the database.
public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _db;

    public RoomRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    // Include loads the bookings together with the rooms, so the caller
    // can check availability without an extra query per room.
    public async Task<IEnumerable<Room>> GetAllAsync()
    {
        return await _db.Rooms
            .Include(r => r.Bookings)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _db.Rooms
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task AddAsync(Room room)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Room room)
    {
        _db.Rooms.Update(room);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room is not null)
        {
            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();
        }
    }
}