using StudyRoomBooking.Data.Repositories;

namespace StudyRoomBooking.Services;

// Domain rules for bookings. They live in a service, not in the controller,
// so they can be unit tested without a web request.
public class BookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IParticipationRepository _participationRepository;
    public BookingService(IBookingRepository bookingRepository, IParticipationRepository participationRepository)
    {
        _bookingRepository = bookingRepository;
        _participationRepository = participationRepository;

    }

    // True if the room is taken, false if it is free, null if the check failed, as mentioned in GitHub PR. 
    // excludeBookingId is used when editing, so a booking is not compared with itself.
    public async Task<bool?> HasOverlapAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)
    {
        return await _bookingRepository.HasOverlapAsync(roomId, start, end, excludeBookingId);
    }

    public async Task<JoinResult> JoinBookingAsync(int bookingId, string userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            return JoinResult.BookingNotFound;
        }
        if (booking.EndTime <= DateTime.Now)
        {
            return JoinResult.BookingEnded;
        }

        var alreadyJoined = await _participationRepository.IsParticipatingAsync(bookingId, userId);
        if (alreadyJoined == null)
        {
            return JoinResult.BookingFailed;
        }
        if (alreadyJoined == true)
        {
            return JoinResult.AlreadyJoined;
        }

        var participants = await _participationRepository.GetByBookingAsync(bookingId);
        if (participants == null || booking.Room == null)
        {
            return JoinResult.BookingFailed;
        }

        if (participants.Count() >= booking.Room.Capacity)
        {
            return JoinResult.BookingFull;
        }
        if (!await _participationRepository.JoinAsync(bookingId, userId))
        {
            return JoinResult.BookingFailed;
        }
        return JoinResult.Success;
    }

    public async Task<bool> LeaveBookingAsync(int bookingId, string userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            return false;
        }
        if (booking.EndTime <= DateTime.Now)
        {
            return false;
        }

        var alreadyJoined = await _participationRepository.IsParticipatingAsync(bookingId, userId);
        if (alreadyJoined != true)
        {
            return false;
        }

        return await _participationRepository.LeaveAsync(bookingId, userId);
    }

}