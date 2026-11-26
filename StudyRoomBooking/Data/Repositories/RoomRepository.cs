using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

// All database access for rooms.
public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<RoomRepository> _logger;

    public RoomRepository(ApplicationDbContext db, ILogger<RoomRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    // Include loads the bookings too, so availability can be checked
    // without one extra query per room.
    public async Task<IEnumerable<Room>?> GetAllAsync()
    {
        try
        {
            return await _db.Rooms
                .Include(r => r.Bookings)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetAllAsync(), error message: {e}", e.Message);
            return null;
        }
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        try
        {
            return await _db.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] FirstOrDefaultAsync() failed in GetByIdAsync() for RoomId {RoomId}, error message: {e}", id, e.Message);
            return null;
        }
    }
        public async Task<bool?> ExistsAsync(int id)
    {
        try
        {
            return await _db.Rooms.AnyAsync(r => r.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError(
                e,
                "[RoomRepository] Failed to check if RoomId {RoomId} exists",
                id);

            return null;
        }
    }

    // Null filters are ignored. Start and end must be provided together.
    public async Task<IEnumerable<Room>?> SearchAsync(DateTime? start, DateTime? end, int? minCapacity, string? location)
    {
        try
        {
            var query = _db.Rooms.Include(r => r.Bookings).AsQueryable();

            if (minCapacity.HasValue)
            {
                query = query.Where(r => r.Capacity >= minCapacity.Value);
            }

            // Used Like instead of Contains because SQLite's instr() is case-sensitive.
            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(r => EF.Functions.Like(r.Location, "%" + location + "%"));
            }

            // Rooms without overlapping bookings.
            if (start.HasValue && end.HasValue)
            {
                query = query.Where(r => !r.Bookings.Any(b => b.StartTime < end.Value && b.EndTime > start.Value));
            }

            return await query.OrderBy(r => r.Name).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] search failed in SearchAsync(), error message: {e}", e.Message);
            return null;
        }
    }

    public async Task<bool> AddAsync(Room room)
    {
        try
        {
            _db.Rooms.Add(room);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] failed to add room {@room}, error message: {e}", room, e.Message);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Room room)
    {
        try
        {
            var existingRoom = await _db.Rooms.FindAsync(room.Id);

            if (existingRoom is null)
            {
                return false;
            }

            existingRoom.Name = room.Name;
            existingRoom.Location = room.Location;
            existingRoom.Capacity = room.Capacity;

            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[RoomRepository] Failed to update RoomId {RoomId}", room.Id);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var room = await _db.Rooms.FindAsync(id);
            if (room is null)
            {
                return false;
            }

            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] failed to delete RoomId {RoomId}, error message: {e}", id, e.Message);
            return false;
        }
    }
}