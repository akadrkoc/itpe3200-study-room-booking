using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<MessageRepository> _logger;

    public MessageRepository(
        ApplicationDbContext db,
        ILogger<MessageRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    // READ: Get messages for a specific booking
    public async Task<IEnumerable<Message>?> GetByBookingAsync(
        int bookingId)
    {
        try
        {
            return await _db.Messages
                .Where(m => m.BookingId == bookingId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to load messages for booking {BookingId}",
                bookingId);

            return null;
        }
    }

    // READ: Get one message
    public async Task<Message?> GetByIdAsync(int id)
    {
        try
        {
            return await _db.Messages
                .FirstOrDefaultAsync(m => m.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to load message {MessageId}",
                id);

            return null;
        }
    }

    // CREATE
    public async Task<bool> AddAsync(Message message)
    {
        try
        {
            _db.Messages.Add(message);
            await _db.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create message");

            return false;
        }
    }

    // UPDATE
    public async Task<bool> UpdateAsync(Message message)
    {
        try
        {
            var existing = await _db.Messages
                .FirstOrDefaultAsync(m => m.Id == message.Id);

            if (existing == null)
                return false;

            existing.Content = message.Content;

            await _db.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to update message {MessageId}",
                message.Id);

            return false;
        }
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var message = await _db.Messages
                .FindAsync(id);

            if (message == null)
                return false;

            _db.Messages.Remove(message);

            await _db.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to delete message {MessageId}",
                id);

            return false;
        }
    }
}