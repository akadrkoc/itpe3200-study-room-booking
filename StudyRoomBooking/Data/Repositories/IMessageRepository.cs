using StudyRoomBooking.Models;

namespace StudyRoomBooking.Data.Repositories;

public interface IMessageRepository
{
    Task<IEnumerable<Message>?> GetByBookingAsync(
        int bookingId);

    Task<Message?> GetByIdAsync(int id);

    Task<bool> AddAsync(Message message);

    Task<bool> UpdateAsync(Message message);

    Task<bool> DeleteAsync(int id);
}