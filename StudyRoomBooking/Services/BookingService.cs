using StudyRoomBooking.Models;


namespace StudyRoomBooking.Services;

public class BookingService
{

  public bool HasOverlap(int roomId, DateTime start, DateTime end, IEnumerable<Booking> bookings, int? excludeBookingId = null)
  {
    return bookings
    .Where(b => b.RoomId == roomId)
    .Where(b => excludeBookingId is null || b.Id != excludeBookingId)
    .Any(b => b.StartTime < end && b.EndTime > start);

  }

}

