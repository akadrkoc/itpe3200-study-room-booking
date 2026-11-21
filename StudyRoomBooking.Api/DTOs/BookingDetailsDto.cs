namespace StudyRoomBooking.Api.DTOs;

// Used by GET /api/bookings/{id}. Adds what the details page needs
// to show "3 of 4 seats taken", also to users who are not logged in.
public class BookingDetailsDto : BookingDto
{
    public int ParticipantCount { get; set; }
    public int RoomCapacity { get; set; }
}
