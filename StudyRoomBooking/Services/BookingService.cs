using StudyRoomBooking.Data.Repositories;

namespace StudyRoomBooking.Services;

// Domain rules for bookings. They live in a service, not in the controller,
// so they can be unit tested without a web request.
public class BookingService
{
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    // True if the room is taken, false if it is free, null if the check failed, as mentioned in GitHub PR. 
    // excludeBookingId is used when editing, so a booking is not compared with itself.
    public async Task<bool?> HasOverlapAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)
    {
        return await _bookingRepository.HasOverlapAsync(roomId, start, end, excludeBookingId);
    }
}